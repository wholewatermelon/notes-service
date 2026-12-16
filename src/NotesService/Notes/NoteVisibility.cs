using NotesService.Data;

namespace NotesService.Notes;

/// <summary>
/// The one place that decides which notes a caller can see. Every endpoint that reads, lists, changes
/// or deletes notes starts from this query, so a draft can't leak through one endpoint forgetting a check.
/// </summary>
public static class NoteVisibility
{
    public static IQueryable<Note> VisibleTo(this IQueryable<Note> notes, string userId) =>
        notes.Where(n => n.Status == NoteStatus.Published || n.AuthorId == userId);
}
