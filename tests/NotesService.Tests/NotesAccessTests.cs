using System.Net;
using System.Net.Http.Json;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>Who may reach a team's notes: authentication and team membership.</summary>
public class NotesAccessTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    [Fact]
    public async Task ListNotes_TeamMember_ReturnsEmptyArray()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes");

        response.EnsureSuccessStatusCode();
        var notes = await response.Content.ReadFromJsonAsync<object[]>();
        Assert.Empty(notes!);
    }

    [Fact]
    public async Task ListNotes_NoToken_Returns401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ListNotes_TokenSignedWithWrongKey_Returns401()
    {
        var wrongKey = Convert.ToBase64String("a-different-key-that-the-service-does-not-trust"u8.ToArray());
        var client = factory.CreateClientWithToken(TestTokens.Create(TestData.Alice, signingKeyBase64: wrongKey));

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ListNotes_ExpiredToken_Returns401()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create(TestData.Alice, expires: DateTime.UtcNow.AddHours(-1)));

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ListNotes_CallerNotInTeam_Returns404ProblemDetails()
    {
        var client = factory.CreateClientAs(TestData.Carol);

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task ListNotes_TeamDoesNotExist_Returns404ProblemDetails()
    {
        var client = factory.CreateClientAs(TestData.Alice);

        var response = await client.GetAsync($"/teams/{TestData.MissingTeam}/notes");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task ListNotes_NoToken_Returns401ProblemDetails()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes");

        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task ListNotes_TokenWithoutSubject_Returns401()
    {
        var client = factory.CreateClientWithToken(TestTokens.Create(userId: null));

        var response = await client.GetAsync($"/teams/{TestData.Team1}/notes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
