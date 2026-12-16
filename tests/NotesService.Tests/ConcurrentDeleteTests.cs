using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using NotesService.Data;
using NotesService.Tests.Infrastructure;

namespace NotesService.Tests;

/// <summary>A note deleted by another request after this one has loaded it, but before it saves.</summary>
public class ConcurrentDeleteTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    [Fact]
    public async Task DeleteNote_NoteDeletedByAnotherRequestBeforeSave_Returns404ProblemDetails()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = CreateClientWhereNoteVanishesBeforeSave(note.Id);

        var response = await client.DeleteAsync($"/teams/{TestData.Team1}/notes/{note.Id}");

        AssertNotFoundProblem(response);
    }

    [Fact]
    public async Task UpdateNote_NoteDeletedByAnotherRequestBeforeSave_Returns404ProblemDetails()
    {
        var note = await factory.InsertNoteAsync(TestData.Team1, TestData.Alice, NoteStatus.Draft);
        var client = CreateClientWhereNoteVanishesBeforeSave(note.Id);

        var response = await client.PutAsJsonAsync(
            $"/teams/{TestData.Team1}/notes/{note.Id}", new { title = "Too late", body = "", status = "draft" });

        AssertNotFoundProblem(response);
    }

    private HttpClient CreateClientWhereNoteVanishesBeforeSave(Guid noteId)
    {
        var client = factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.ConfigureDbContext<NotesDbContext>(options =>
                    options.AddInterceptors(new DeleteNoteBeforeSave(noteId)))))
            .CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", TestTokens.Create(TestData.Alice));
        return client;
    }

    private static void AssertNotFoundProblem(HttpResponseMessage response) =>
        Assert.Equal(
            (HttpStatusCode.NotFound, "application/problem+json"),
            (response.StatusCode, response.Content.Headers.ContentType?.MediaType));

    /// <summary>Stands in for the other request, so the race happens every time instead of by luck.</summary>
    private sealed class DeleteNoteBeforeSave(Guid noteId) : SaveChangesInterceptor
    {
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            await eventData.Context!.Set<Note>().Where(n => n.Id == noteId).ExecuteDeleteAsync(cancellationToken);
            return result;
        }
    }
}
