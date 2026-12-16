using NotesService.Data;

namespace NotesService.Notes;

/// <summary>
/// The one place that decides which notes a caller can see. Every endpoint that reads, lists, changes
/// or deletes notes starts from this query, so a draft can't leak through one endpoint forgetting a check.
/// </summary>
public static class NoteVisibility
{
    /// <summary>
    /// Notes in the team that are published, or are the caller's own drafts. Assumes the caller's team
    /// membership was already checked (TeamMembershipFilter).
    /// </summary>
    public static IQueryable<Note> VisibleTo(this IQueryable<Note> notes, int teamId, string userId) =>
        notes.Where(n => n.TeamId == teamId && (n.Status == NoteStatus.Published || n.AuthorId == userId));
}
