using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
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

    [Fact]
    public async Task UpdateNote_AuthorReplacesNote_PersistsTheChange()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = factory.CreateClientAs(TestData.Alice);

        await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "New title", body = "New body", status = "draft" });

        var stored = await ReadStoredNoteAsync(note.Id);
        Assert.Equivalent(new { Title = "New title", Body = "New body" }, stored);
    }

    [Fact]
    public async Task UpdateNote_AuthorReplacesNote_MovesUpdatedAtForwardAndKeepsIdentityFields()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        await SetTimestampsAsync(note.Id, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var client = factory.CreateClientAs(TestData.Alice);

        await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "New title", body = "", status = "draft" });

        var stored = await ReadStoredNoteAsync(note.Id);
        Assert.Equal(
            (note.Id, TestData.Alice, TestData.Team1, new DateTime(2020, 1, 1), true),
            (stored.Id, stored.AuthorId, stored.TeamId, stored.CreatedAt, stored.UpdatedAt > stored.CreatedAt));
    }

    [Fact]
    public async Task UpdateNote_PublishDraft_TeammateCanThenReadIt()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var alice = factory.CreateClientAs(TestData.Alice);
        var bob = factory.CreateClientAs(TestData.Bob);

        var update = await alice.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "Shared", body = "", status = "published" });
        var read = await bob.GetAsync($"/teams/{TestData.Team1}/notes/{note.Id}");

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (update.StatusCode, read.StatusCode));
    }

    [Fact]
    public async Task UpdateNote_PublishDraft_ReturnsPublishedStatus()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "Shared", body = "", status = "published" });

        var updated = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equal("published", updated!.Status);
    }

    [Fact]
    public async Task UpdateNote_UnpublishPublishedNote_TeammateGets404Again()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published);
        var alice = factory.CreateClientAs(TestData.Alice);
        var bob = factory.CreateClientAs(TestData.Bob);
        var url = $"/teams/{TestData.Team1}/notes/{note.Id}";
        var beforeUnpublish = await bob.GetAsync(url);

        await alice.PutAsJsonAsync(url, new { title = "Back to draft", body = "", status = "draft" });
        var afterUnpublish = await bob.GetAsync(url);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.NotFound), (beforeUnpublish.StatusCode, afterUnpublish.StatusCode));
    }

    [Theory]
    [InlineData("{ \"title\": \"T\", \"body\": \"B\" }")]
    [InlineData("{ \"title\": \"T\", \"body\": \"B\", \"status\": null }")]
    public async Task UpdateNote_StatusMissingOrNull_Returns400WithStatusErrorAndLeavesNoteUnchanged(string json)
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "Original");
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PutAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new StringContent(json, Encoding.UTF8, "application/json"));

        await AssertValidationErrorsAsync(response, "status");
        var stored = await ReadStoredNoteAsync(note.Id);
        Assert.Equivalent(new { Title = "Original", Status = NoteStatus.Published }, stored);
    }

    [Fact]
    public async Task UpdateNote_InvalidTitleBodyAndMissingStatus_Returns400WithAllErrors()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = " ", body = new string('a', 10_001) });

        await AssertValidationErrorsAsync(response, "title", "body", "status");
    }

    [Fact]
    public async Task UpdateNote_BodyOmitted_StoresEmptyBody()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "Title only", status = "draft" });

        var updated = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equal("", updated!.Body);
    }

    [Theory]
    [InlineData("\"archived\"")]
    [InlineData("1")]
    [InlineData("0")]
    public async Task UpdateNote_UnknownOrIntegerStatus_Returns400ProblemDetailsAndLeavesNoteUnchanged(string status)
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "Original");
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PutAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}",
            new StringContent($$"""{ "title": "T", "body": "B", "status": {{status}} }""", Encoding.UTF8, "application/json"));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest);
        var stored = await ReadStoredNoteAsync(note.Id);
        Assert.Equivalent(new { Title = "Original", Status = NoteStatus.Published }, stored);
    }

    [Fact]
    public async Task UpdateNote_InvalidFieldsOnSomeoneElsesDraft_Returns404NotValidationError()
    {
        var draft = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = factory.CreateClientAs(TestData.Bob);

        var response = await client.PutAsJsonAsync($"/teams/{TestData.Team1}/notes/{draft.Id}", new { title = "" });

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateNote_InvalidFieldsOnSomeoneElsesPublishedNote_Returns403NotValidationError()
    {
        var published = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published);
        var client = factory.CreateClientAs(TestData.Bob);

        var response = await client.PutAsJsonAsync($"/teams/{TestData.Team1}/notes/{published.Id}", new { title = "" });

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
    }

    [Theory]
    [InlineData(TestData.Team2, TestData.Carol, NoteStatus.Published)] // another team's note
    [InlineData(TestData.Team1, TestData.Alice, NoteStatus.Draft)] // a teammate's draft
    public async Task UpdateNote_NoteNotVisibleToCaller_Returns404ProblemDetails(
        int noteTeamId, string authorId, NoteStatus noteStatus)
    {
        var note = await factory.InsertNoteAsync(noteTeamId, authorId, noteStatus);
        var client = factory.CreateClientAs(TestData.Bob);

        var response = await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "Hijack", body = "", status = "published" });

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateNote_NoteDoesNotExist_Returns404ProblemDetails()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{Guid.NewGuid()}", new { title = "Title", body = "", status = "draft" });

        await AssertProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateNote_TeammateUpdatesPublishedNote_Returns403ProblemDetails()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published);
        var client = factory.CreateClientAs(TestData.Bob);

        var response = await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "Hijack", body = "Changed", status = "draft" });

        await AssertProblemAsync(response, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateNote_TeammateUpdatesPublishedNote_LeavesNoteUnchanged()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Published, title: "Original");
        var client = factory.CreateClientAs(TestData.Bob);

        await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "Hijack", body = "Changed", status = "draft" });

        var stored = await ReadStoredNoteAsync(note.Id);
        Assert.Equivalent(
            new { Title = "Original", Body = "Some text", Status = NoteStatus.Published, note.UpdatedAt },
            stored);
    }

    private static async Task AssertValidationErrorsAsync(HttpResponseMessage response, params string[] fields)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Equal(fields.Order(), problem!.Errors.Keys.Order());
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(
            (expected, "application/problem+json"),
            (response.StatusCode, response.Content.Headers.ContentType?.MediaType));
    }

    private async Task<Note> ReadStoredNoteAsync(Guid id)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
        return await db.Notes.AsNoTracking().SingleAsync(n => n.Id == id);
    }

    /// <summary>Back-dates a note, so "updatedAt moved forward" needs no sleeping.</summary>
    private async Task SetTimestampsAsync(Guid id, DateTime at)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
        var note = await db.Notes.SingleAsync(n => n.Id == id);
        note.CreatedAt = at;
        note.UpdatedAt = at;
        await db.SaveChangesAsync();
    }
}
