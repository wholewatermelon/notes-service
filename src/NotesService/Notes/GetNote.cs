using Microsoft.EntityFrameworkCore;
using NotesService.Data;

namespace NotesService.Notes;

public static class GetNote
{
    public static void MapGetNote(this RouteGroupBuilder notes) =>
        notes.MapGet("/{id:guid}", Handle);

    private static async Task<IResult> Handle(int teamId, Guid id, NotesDbContext db)
    {
        var note = await db.Notes.FirstOrDefaultAsync(n => n.Id == id);

        return note is null
            ? TypedResults.Problem(statusCode: StatusCodes.Status404NotFound)
            : TypedResults.Ok(NoteResponse.From(note));
    }
}
