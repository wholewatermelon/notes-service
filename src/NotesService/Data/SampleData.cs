using Microsoft.EntityFrameworkCore;

namespace NotesService.Data;

/// <summary>
/// Fixed teams and members. There are no team management endpoints, so this is the only way
/// teams exist. User IDs match the "sub" claim, e.g. from `dotnet user-jwts create --name alice`.
/// </summary>
public static class SampleData
{
    public const int Team1Id = 1;
    public const int Team2Id = 2;

    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>().HasData(
            new Team { Id = Team1Id, Name = "Team 1" },
            new Team { Id = Team2Id, Name = "Team 2" });

        modelBuilder.Entity<TeamMember>().HasData(
            new TeamMember { TeamId = Team1Id, UserId = "alice" },
            new TeamMember { TeamId = Team1Id, UserId = "bob" },
            new TeamMember { TeamId = Team2Id, UserId = "carol" });
    }
}
