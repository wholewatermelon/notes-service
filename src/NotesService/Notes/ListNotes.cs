using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using NotesService.Auth;
using NotesService.Data;

namespace NotesService.Notes;

public static class ListNotes
{
    public static void MapListNotes(this RouteGroupBuilder notes) =>
        notes.MapGet("/", Handle);

    private static async Task<IResult> Handle(int teamId, string? search, ClaimsPrincipal user, NotesDbContext db)
    {
        var query = db.Notes.AsNoTracking().VisibleTo(teamId, user.GetUserId());

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{EscapeLike(search.Trim())}%";
            query = query.Where(n => EF.Functions.Like(n.Title, pattern, "\\") || EF.Functions.Like(n.Body, pattern, "\\"));
        }

        var notes = await query
            .OrderByDescending(n => n.UpdatedAt).ThenBy(n => n.Id)
            .ToListAsync();

        return TypedResults.Ok(notes.Select(NoteResponse.From));
    }

    // Makes %, _ and the escape character match themselves instead of acting as LIKE wildcards.
    private static string EscapeLike(string text) =>
        text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
