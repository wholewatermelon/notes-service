using Microsoft.Extensions.DependencyInjection;
using NotesService.Data;

namespace NotesService.Tests.Infrastructure;

/// <summary>
/// Puts notes straight into the test database, for states the API can't reach yet or that a test
/// shouldn't depend on another endpoint to set up (e.g. a published note).
/// </summary>
public static class TestNotes
{
    public static async Task<Note> InsertNoteAsync(
        this NotesApiFactory factory, int teamId, string authorId, NoteStatus status, string title = "A note",
        DateTime? updatedAt = null, string body = "Some text")
    {
        var now = updatedAt ?? DateTime.UtcNow;
        var note = new Note
        {
            Id = Guid.NewGuid(),
            TeamId = teamId,
            AuthorId = authorId,
            Title = title,
            Body = body,
            Status = status,
            CreatedAt = now,
            UpdatedAt = now,
        };

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
        db.Notes.Add(note);
        await db.SaveChangesAsync();

        return note;
    }
}
