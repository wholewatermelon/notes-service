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
}
