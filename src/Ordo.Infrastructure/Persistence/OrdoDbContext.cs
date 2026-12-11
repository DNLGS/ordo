using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Ordo.Domain.Preferences;
using Ordo.Domain.Projects;
using Ordo.Domain.Tasks;

namespace Ordo.Infrastructure.Persistence;

public sealed class OrdoDbContext(DbContextOptions<OrdoDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<UserPreferences> Preferences => Set<UserPreferences>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Project>(e =>
        {
            e.ToTable("projects");
            e.Property(p => p.Id).ValueGeneratedNever();
            e.Property(p => p.Name).HasMaxLength(Project.NameMaxLength);
            e.Property(p => p.Description).HasMaxLength(Project.DescriptionMaxLength);
            e.HasIndex(p => new { p.OwnerId, p.IsArchived });
        });

        builder.Entity<TaskItem>(e =>
        {
            e.ToTable("tasks");
            e.Property(t => t.Id).ValueGeneratedNever();
            e.Property(t => t.Title).HasMaxLength(TaskItem.TitleMaxLength);
            e.Property(t => t.Description).HasMaxLength(TaskItem.DescriptionMaxLength);
            e.HasOne<Project>().WithMany().HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(t => new { t.ProjectId, t.Status, t.Position });
            e.HasIndex(t => new { t.OwnerId, t.DueDate });
        });

        builder.Entity<UserPreferences>(e =>
        {
            e.ToTable("user_preferences");
            e.HasKey(p => p.OwnerId);
        });
    }
}
