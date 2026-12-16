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

        // Visible but not theirs: a published note. Only the author may change it (DECISIONS.md #6, #10).
        if (note.AuthorId != user.GetUserId())
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden);
        }

        var errors = NoteValidation.Validate(request.Title, request.Body);
        if (request.Status is null)
        {
            // Required, so a client that forgets it can't silently unpublish a note.
            errors["status"] = ["Status is required (draft or published)."];
        }

        if (errors.Count > 0)
        {
            return TypedResults.ValidationProblem(errors);
        }

        note.Title = request.Title!;
        note.Body = request.Body ?? "";
        note.Status = request.Status!.Value;
        note.UpdatedAt = DateTime.UtcNow;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request deleted the note after this one loaded it.
            return TypedResults.Problem(statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.Ok(NoteResponse.From(note));
    }
}
