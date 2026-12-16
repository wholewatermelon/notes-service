using System.Net.Http.Json;
using NotesService.Data;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>
/// GET /teams/{teamId}/notes?search=... Tests share one database, so each uses its own unique search
/// text and asserts on specific note IDs.
/// </summary>
public class SearchNotesTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    private async Task<Guid[]> SearchAsAsync(string userId, string search, int teamId = TestData.Team1)
    {
        var client = factory.CreateClientAs(userId);
        var notes = await client.GetFromJsonAsync<NoteJson[]>(
            $"/teams/{teamId}/notes?search={Uri.EscapeDataString(search)}");
        return notes!.Select(n => n.Id).ToArray();
    }

    [Fact]
    public async Task SearchNotes_TextInTitle_ReturnsOnlyMatchingNote()
    {
        var match = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "zq1title standup");
        await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "Unrelated");

        var ids = await SearchAsAsync(TestData.Alice, "zq1title");

        Assert.Equal([match.Id], ids);
    }

    [Fact]
    public async Task SearchNotes_TextInBody_ReturnsOnlyMatchingNote()
    {
        var match = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, body: "notes about zq2body today");
        await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, body: "Unrelated");

        var ids = await SearchAsAsync(TestData.Alice, "zq2body");

        Assert.Equal([match.Id], ids);
    }

    [Fact]
    public async Task SearchNotes_PercentInSearch_IsMatchedLiterally()
    {
        var literal = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, body: "zq3 grew 100% overnight");
        await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, body: "zq3 grew 1000 overnight");

        var ids = await SearchAsAsync(TestData.Alice, "zq3 grew 100%");

        Assert.Equal([literal.Id], ids);
    }

    [Fact]
    public async Task SearchNotes_UnderscoreInSearch_IsMatchedLiterally()
    {
        var literal = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "zq4_a");
        await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "zq4xa");

        var ids = await SearchAsAsync(TestData.Alice, "zq4_a");

        Assert.Equal([literal.Id], ids);
    }

    [Fact]
    public async Task SearchNotes_BackslashInSearch_IsMatchedLiterally()
    {
        var literal = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: @"zq5\");
        await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "zq5%");

        var ids = await SearchAsAsync(TestData.Alice, @"zq5\");

        Assert.Equal([literal.Id], ids);
    }

    [Fact]
    public async Task SearchNotes_DifferentCase_StillMatches()
    {
        var match = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "ZQ6 Standup");

        var ids = await SearchAsAsync(TestData.Alice, "zq6 STANDUP");

        Assert.Equal([match.Id], ids);
    }

    [Fact]
    public async Task SearchNotes_SurroundingSpaces_AreTrimmed()
    {
        var match = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "zq7standup");

        var ids = await SearchAsAsync(TestData.Alice, "  zq7standup  ");

        Assert.Equal([match.Id], ids);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SearchNotes_EmptyOrWhitespace_ReturnsFullList(string search)
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "zq8 anything");

        var ids = await SearchAsAsync(TestData.Alice, search);

        Assert.Contains(note.Id, ids);
    }

    [Fact]
    public async Task SearchNotes_NoMatches_ReturnsEmptyArray()
    {
        await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "zq9 something");

        var ids = await SearchAsAsync(TestData.Alice, "zq9-not-present");

        Assert.Empty(ids);
    }

    [Fact]
    public async Task SearchNotes_MatchingTeammatesDraftAndPublishedNote_ReturnsOnlyPublishedNote()
    {
        await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft, title: "zq10 secret");
        var published = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "zq10 shared");

        var ids = await SearchAsAsync(TestData.Bob, "zq10");

        Assert.Equal([published.Id], ids);
    }

    [Fact]
    public async Task SearchNotes_MatchingOwnDraft_IsReturned()
    {
        var ownDraft = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft, title: "zq12 my draft");

        var ids = await SearchAsAsync(TestData.Alice, "zq12");

        Assert.Equal([ownDraft.Id], ids);
    }

    [Fact]
    public async Task SearchNotes_MatchingOtherTeamsNote_IsNotReturned()
    {
        var otherTeams = await factory.InsertNoteAsync(TestData.Team2, TestData.Carol, NoteStatus.Published, title: "zq11 elsewhere");

        var ids = await SearchAsAsync(TestData.Alice, "zq11");

        Assert.DoesNotContain(otherTeams.Id, ids);
    }
}
