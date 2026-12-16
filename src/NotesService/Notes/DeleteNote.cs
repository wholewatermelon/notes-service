using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NotesService.Auth;
using NotesService.Data;

namespace NotesService.Notes;

public static class DeleteNote
{
    public static void MapDeleteNote(this RouteGroupBuilder notes) =>
        notes.MapDelete("/{id:guid}", Handle);

    private static async Task<IResult> Handle(int teamId, Guid id, ClaimsPrincipal user, NotesDbContext db)
    {
        var note = await db.Notes.VisibleTo(teamId, user.GetUserId()).FirstOrDefaultAsync(n => n.Id == id);
        if (note is null)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
        }

        if (note.AuthorId != user.GetUserId())
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden);
        }

        db.Notes.Remove(note);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request deleted the note after this one loaded it.
            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.NoContent();
    }
}
