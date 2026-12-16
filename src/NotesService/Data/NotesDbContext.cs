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
        });

        SampleData.Seed(modelBuilder);
    }
}
