using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NotesService.Auth;
using NotesService.Data;

namespace NotesService.Notes;

public static class UpdateNote
{
    public record Request(string? Title, string? Body, NoteStatus? Status);

    public static void MapUpdateNote(this RouteGroupBuilder notes) =>
        notes.MapPut("/{id:guid}", Handle);

    private static async Task<IResult> Handle(
        int teamId, Guid id, Request request, ClaimsPrincipal user, NotesDbContext db)
    {
        var note = await db.Notes.VisibleTo(teamId, user.GetUserId()).FirstOrDefaultAsync(n => n.Id == id);

        if (note is null)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
        }

        note.Title = request.Title!;
        note.Body = request.Body ?? "";
        await db.SaveChangesAsync();

        return TypedResults.Ok(NoteResponse.From(note));
    }
}
