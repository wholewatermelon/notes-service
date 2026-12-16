using Microsoft.EntityFrameworkCore;

namespace NotesService.Data;

public class NotesDbContext(DbContextOptions<NotesDbContext> options) : DbContext(options)
{
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Note> Notes => Set<Note>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeamMember>(member =>
        {
            member.HasKey(m => new { m.TeamId, m.UserId });
            member.HasOne<Team>().WithMany().HasForeignKey(m => m.TeamId);
        });

        modelBuilder.Entity<Note>(note =>
        {
            note.HasOne<Team>().WithMany().HasForeignKey(n => n.TeamId);
            note.Property(n => n.Status).HasConversion<string>();
            note.HasIndex(n => n.TeamId);

            // SQLite doesn't store DateTimeKind; everything is written as UTC, so mark it UTC on the way
            // back out and the JSON keeps its "Z".
            note.Property(n => n.CreatedAt).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            note.Property(n => n.UpdatedAt).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        });

        SampleData.Seed(modelBuilder);
    }
}
