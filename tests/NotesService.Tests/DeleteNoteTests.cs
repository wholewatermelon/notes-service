using System.Net;
using NotesService.Data;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>DELETE /teams/{teamId}/notes/{id}: only the author can delete; 404 hides what the caller can't see.</summary>
public class DeleteNoteTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    private Task<HttpResponseMessage> DeleteAsAsync(string userId, int teamId, Guid noteId) =>
        factory.CreateClientAs(userId).DeleteAsync($"/teams/{teamId}/notes/{noteId}");

    private async Task<HttpStatusCode> GetStatusAsAsync(string userId, int teamId, Guid noteId)
    {
        var response = await factory.CreateClientAs(userId).GetAsync($"/teams/{teamId}/notes/{noteId}");
        return response.StatusCode;
    }

    [Fact]
    public async Task DeleteNote_AuthorsOwnDraft_Returns204AndNoteIsGone()
    {
        var draft = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);

        var response = await DeleteAsAsync(TestData.Alice, TestData.Team1, draft.Id);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, await GetStatusAsAsync(TestData.Alice, TestData.Team1, draft.Id));
    }

    [Fact]
    public async Task DeleteNote_TeammatesPublishedNote_Returns403ProblemDetailsAndNoteSurvives()
    {
        var published = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published);

        var response = await DeleteAsAsync(TestData.Bob, TestData.Team1, published.Id);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.OK, await GetStatusAsAsync(TestData.Alice, TestData.Team1, published.Id));
    }

    [Fact]
    public async Task DeleteNote_AuthorsOwnPublishedNote_Returns204AndNoteIsGone()
    {
        var published = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published);

        var response = await DeleteAsAsync(TestData.Alice, TestData.Team1, published.Id);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, await GetStatusAsAsync(TestData.Alice, TestData.Team1, published.Id));
    }

    [Fact]
    public async Task DeleteNote_TeammatesDraft_Returns404ProblemDetailsAndDraftSurvives()
    {
        var draft = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);

        var response = await DeleteAsAsync(TestData.Bob, TestData.Team1, draft.Id);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.OK, await GetStatusAsAsync(TestData.Alice, TestData.Team1, draft.Id));
    }

    [Fact]
    public async Task DeleteNote_NoteOfAnotherTeam_Returns404ProblemDetailsAndNoteSurvives()
    {
        var otherTeamsNote = await factory.InsertNoteAsync(TestData.Team2, TestData.Carol, NoteStatus.Published);

        var response = await DeleteAsAsync(TestData.Alice, TestData.Team1, otherTeamsNote.Id);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.OK, await GetStatusAsAsync(TestData.Carol, TestData.Team2, otherTeamsNote.Id));
    }

    [Fact]
    public async Task DeleteNote_NoteDoesNotExist_Returns404ProblemDetails()
    {
        var response = await DeleteAsAsync(TestData.Alice, TestData.Team1, Guid.NewGuid());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
