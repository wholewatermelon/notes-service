using System.Net;
using System.Net.Http.Json;
using NotesService.Data;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>PUT /teams/{teamId}/notes/{id}: the author replacing a note and publishing or unpublishing it.</summary>
public class UpdateNoteTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    [Fact]
    public async Task UpdateNote_AuthorReplacesNote_Returns200WithUpdatedNote()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "New title", body = "New body", status = "draft" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equivalent(new { note.Id, Title = "New title", Body = "New body" }, updated);
    }
}
