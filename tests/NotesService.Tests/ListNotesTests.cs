using System.Net.Http.Json;
using NotesService.Data;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>
/// GET /teams/{teamId}/notes. Tests share one database, so they assert on specific note IDs
/// rather than on the whole list.
/// </summary>
public class ListNotesTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    private async Task<NoteJson[]> ListAsAsync(string userId, int teamId = TestData.Team1)
    {
        var client = factory.CreateClientAs(userId);
        var notes = await client.GetFromJsonAsync<NoteJson[]>($"/teams/{teamId}/notes");
        return notes!;
    }

    [Fact]
    public async Task ListNotes_TeammatesPublishedNoteAndOwnDraft_ReturnsBoth()
    {
        var published = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published);
        var ownDraft = await factory.InsertNoteAsync(TestData.Team1, TestData.Bob, NoteStatus.Draft);

        var notes = await ListAsAsync(TestData.Bob);

        Assert.Contains(published.Id, notes.Select(n => n.Id));
        Assert.Contains(ownDraft.Id, notes.Select(n => n.Id));
    }

    [Fact]
    public async Task ListNotes_TeammatesDraft_IsNotReturned()
    {
        var teammatesDraft = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);

        var notes = await ListAsAsync(TestData.Bob);

        Assert.DoesNotContain(teammatesDraft.Id, notes.Select(n => n.Id));
    }

    [Fact]
    public async Task ListNotes_OtherTeamsNote_IsNotReturned()
    {
        var otherTeamsNote = await factory.InsertNoteAsync(TestData.Team2, TestData.Carol, NoteStatus.Published);

        var notes = await ListAsAsync(TestData.Alice);

        Assert.DoesNotContain(otherTeamsNote.Id, notes.Select(n => n.Id));
    }

    [Fact]
    public async Task ListNotes_Several_ReturnsMostRecentlyUpdatedFirst()
    {
        // Own factory: the exact order is only checkable on a database no other test writes to.
        using var ownFactory = new NotesApiFactory();
        var baseTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var oldest = await ownFactory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, updatedAt: baseTime);
        var newest = await ownFactory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, updatedAt: baseTime.AddHours(2));
        var middle = await ownFactory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, updatedAt: baseTime.AddHours(1));
        var client = ownFactory.CreateClientAs(TestData.Alice);

        var notes = await client.GetFromJsonAsync<NoteJson[]>($"/teams/{TestData.Team1}/notes");

        Assert.Equal([newest.Id, middle.Id, oldest.Id], notes!.Select(n => n.Id));
    }

    [Fact]
    public async Task ListNotes_SameUpdatedAt_OrdersByIdSoTheOrderIsStable()
    {
        using var ownFactory = new NotesApiFactory();
        var sameTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var ids = new List<Guid>();
        for (var i = 0; i < 8; i++)
        {
            var note = await ownFactory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, updatedAt: sameTime);
            ids.Add(note.Id);
        }
        var client = ownFactory.CreateClientAs(TestData.Alice);

        var notes = await client.GetFromJsonAsync<NoteJson[]>($"/teams/{TestData.Team1}/notes");

        // SQLite stores GUIDs as upper-case text, so that is the order the database sorts them in.
        var expected = ids.OrderBy(id => id.ToString().ToUpperInvariant(), StringComparer.Ordinal);
        Assert.Equal(expected, notes!.Select(n => n.Id));
    }
}
