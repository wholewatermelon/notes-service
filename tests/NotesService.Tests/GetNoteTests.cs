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
}
