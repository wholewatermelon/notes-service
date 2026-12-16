using System.Net;
using System.Net.Http.Json;
using NotesService.Data;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>GET /teams/{teamId}/notes/{id}: reading one note, respecting draft visibility.</summary>
public class GetNoteTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    [Fact]
    public async Task GetNote_AuthorsOwnDraft_Returns200WithNote()
    {
        var draft = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft, title: "My draft");
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes/{draft.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var note = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equivalent(new { draft.Id, Title = "My draft", Status = "draft" }, note);
    }

    [Fact]
    public async Task GetNote_TeammatesDraft_Returns404ProblemDetails()
    {
        var draft = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = factory.CreateClientAs(TestData.Bob);

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes/{draft.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetNote_TeammatesPublishedNote_Returns200WithNote()
    {
        var published = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published);
        var client = factory.CreateClientAs(TestData.Bob);

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes/{published.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var note = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equivalent(new { published.Id, AuthorId = TestData.Alice, Status = "published" }, note);
    }

    [Fact]
    public async Task GetNote_PublishedNoteOfAnotherTeam_Returns404ProblemDetails()
    {
        // Alice is in team 1 only, so she must not reach team 2's note through team 1's URL.
        var otherTeamsNote = await factory.InsertNoteAsync(TestData.Team2, TestData.Carol, NoteStatus.Published);
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes/{otherTeamsNote.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetNote_NoteDoesNotExist_Returns404ProblemDetails()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetNote_ReadBackFromDatabase_ReturnsTimestampsAsUtc()
    {
        // SQLite stores no DateTimeKind, so this checks the UTC "Z" survives the round trip.
        var stored = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = factory.CreateClientAs(TestData.Alice);

        var note = await client.GetFromJsonAsync<NoteJson>($"/teams/{TestData.Team1}/notes/{stored.Id}");

        Assert.Equal((true, true), (note!.CreatedAt.EndsWith('Z'), note.UpdatedAt.EndsWith('Z')));
    }
}
