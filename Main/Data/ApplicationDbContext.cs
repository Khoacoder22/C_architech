using Main.models.Entities;
using Main.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Main.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base (options) { }
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();  
    public DbSet<Score> Scores => Set<Score>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasIndex(s => s.Email)
                  .IsUnique()
                  .HasDatabaseName("IX_Students_Email");

            entity.HasIndex(s => s.FullName)
                  .HasDatabaseName("IX_Students_FullName");
        });

        modelBuilder.Entity<Score>(entity =>
        {

        });
    }
}
