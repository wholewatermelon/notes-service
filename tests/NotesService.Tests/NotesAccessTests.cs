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
}
