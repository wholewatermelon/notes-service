using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>POST /teams/{teamId}/notes: creating a draft note.</summary>
public class CreateNoteTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    [Fact]
    public async Task CreateNote_ValidNote_Returns201WithDraftNote()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { title = "Plan", body = "Ship v1" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var note = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equivalent(
            new { TeamId = TestData.Team1, AuthorId = TestData.Alice, Title = "Plan", Body = "Ship v1", Status = "draft" },
            note);
    }

    [Fact]
    public async Task CreateNote_ValidNote_ReturnsLocationOfNewNote()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { title = "Plan", body = "" });

        var note = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equal($"/teams/{TestData.Team1}/notes/{note!.Id}", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task CreateNote_ValidNote_SetsUpdatedAtEqualToCreatedAt()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { title = "Plan", body = "" });

        var note = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equal(note!.CreatedAt, note.UpdatedAt);
    }

    [Fact]
    public async Task CreateNote_MissingTitle_Returns400WithTitleError()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { body = "No title" });

        await AssertValidationErrorAsync(response, "title");
    }

    [Fact]
    public async Task CreateNote_WhitespaceTitle_Returns400WithTitleError()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { title = "   ", body = "" });

        await AssertValidationErrorAsync(response, "title");
    }

    [Fact]
    public async Task CreateNote_TitleOver200Characters_Returns400WithTitleError()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { title = new string('a', 201), body = "" });

        await AssertValidationErrorAsync(response, "title");
    }

    [Fact]
    public async Task CreateNote_TitleOf200Characters_Returns201()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { title = new string('a', 200), body = "" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateNote_BodyOver10000Characters_Returns400WithBodyError()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { title = "Plan", body = new string('a', 10_001) });

        await AssertValidationErrorAsync(response, "body");
    }

    [Fact]
    public async Task CreateNote_BodyOmitted_Returns201WithEmptyBody()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsJsonAsync($"/teams/{TestData.Team1}/notes", new { title = "Title only" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var note = await response.Content.ReadFromJsonAsync<NoteJson>();
        Assert.Equal("", note!.Body);
    }

    [Theory]
    [InlineData("{ \"title\": ")]
    [InlineData("")]
    [InlineData("null")]
    public async Task CreateNote_MalformedOrMissingJson_Returns400ProblemDetails(string json)
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.PostAsync(
            $"/teams/{TestData.Team1}/notes", new StringContent(json, Encoding.UTF8, "application/json"));

        Assert.Equal(
            (HttpStatusCode.BadRequest, "application/problem+json"),
            (response.StatusCode, response.Content.Headers.ContentType?.MediaType));
    }

    private static async Task AssertValidationErrorAsync(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Contains(field, problem!.Errors.Keys);
    }
}
