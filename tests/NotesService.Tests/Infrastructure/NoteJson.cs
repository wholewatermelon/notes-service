namespace NotesService.Tests.Infrastructure;

/// <summary>
/// A note as it appears on the wire. Status and timestamps stay strings so tests check the exact JSON
/// (lowercase status, UTC "Z" suffix) rather than what a deserializer would accept.
/// </summary>
public record NoteJson(
    Guid Id,
    int TeamId,
    string AuthorId,
    string Title,
    string Body,
    string Status,
    string CreatedAt,
    string UpdatedAt);
