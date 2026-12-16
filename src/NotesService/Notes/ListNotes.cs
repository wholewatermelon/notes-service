using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NotesService.Auth;
using NotesService.Data;

namespace NotesService.Notes;

public static class ListNotes
{
    public static void MapListNotes(this RouteGroupBuilder notes) =>
        notes.MapGet("/", Handle);

    private static async Task<IResult> Handle(int teamId, ClaimsPrincipal user, NotesDbContext db)
    {
        var notes = await db.Notes.AsNoTracking()
            .VisibleTo(teamId, user.GetUserId())
            .OrderByDescending(n => n.UpdatedAt).ThenBy(n => n.Id)
            .ToListAsync();

        return TypedResults.Ok(notes.Select(NoteResponse.From));
    }
}
