using NotesService.Data;

namespace NotesService.Notes;

/// <summary>A note as returned by the API, so the entity can change without changing the contract.</summary>
public record NoteResponse(
    Guid Id,
    int TeamId,
    string AuthorId,
    string Title,
    string Body,
    NoteStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static NoteResponse From(Note note) => new(
        note.Id, note.TeamId, note.AuthorId, note.Title, note.Body, note.Status, note.CreatedAt, note.UpdatedAt);
}
