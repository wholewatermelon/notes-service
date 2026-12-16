using System.Security.Claims;
using NotesService.Auth;
using NotesService.Data;

namespace NotesService.Notes;

public static class CreateNote
{
    public record Request(string? Title, string? Body);

    public static void MapCreateNote(this RouteGroupBuilder notes) =>
        notes.MapPost("/", Handle);

    private static async Task<IResult> Handle(int teamId, Request request, ClaimsPrincipal user, NotesDbContext db)
    {
        var errors = NoteValidation.Validate(request.Title, request.Body);
        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        var now = DateTime.UtcNow;
        var note = new Note
        {
            Id = Guid.NewGuid(),
            TeamId = teamId,
            AuthorId = user.GetUserId(),
            Title = request.Title!,
            Body = request.Body ?? "",
            Status = NoteStatus.Draft,
            CreatedAt = now,
            UpdatedAt = now,
        };

        db.Notes.Add(note);
        await db.SaveChangesAsync();

        return TypedResults.Created($"/teams/{teamId}/notes/{note.Id}", NoteResponse.From(note));
    }
}
