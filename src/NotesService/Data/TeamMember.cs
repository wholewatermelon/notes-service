namespace NotesService.Data;

/// <summary>A user (the JWT "sub") belonging to a team.</summary>
public class TeamMember
{
    public int TeamId { get; set; }
    public required string UserId { get; set; }
}
