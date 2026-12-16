namespace NotesService.Data;

public class Note
{
    public Guid Id { get; set; }
    public int TeamId { get; set; }
    public required string AuthorId { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    public NoteStatus Status { get; set; }

    // UTC DateTime rather than DateTimeOffset: EF Core's SQLite provider can't ORDER BY DateTimeOffset.
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public enum NoteStatus
{
    Draft,
    Published,
}
