using Microsoft.EntityFrameworkCore;
using Ordo.Domain.Preferences;
using Ordo.Domain.Projects;
using Ordo.Domain.Tasks;

namespace Ordo.Infrastructure.Persistence;

internal sealed class ProjectRepository(OrdoDbContext db) : IProjectRepository
{
    public Task<Project?> GetAsync(Guid id, string ownerId, CancellationToken ct = default) =>
        db.Projects.SingleOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId, ct);

    public async Task<IReadOnlyList<Project>> ListAsync(string ownerId, bool archived, CancellationToken ct = default) =>
        await db.Projects.Where(p => p.OwnerId == ownerId && p.IsArchived == archived).OrderBy(p => p.Name).ToListAsync(ct);

    public void Add(Project project) => db.Projects.Add(project);
}

internal sealed class TaskItemRepository(OrdoDbContext db) : ITaskItemRepository
{
    public Task<TaskItem?> GetAsync(Guid id, string ownerId, CancellationToken ct = default) =>
        db.Tasks.SingleOrDefaultAsync(t => t.Id == id && t.OwnerId == ownerId, ct);

    public async Task<IReadOnlyList<TaskItem>> ListByProjectAsync(Guid projectId, string ownerId, CancellationToken ct = default) =>
        await db.Tasks.Where(t => t.ProjectId == projectId && t.OwnerId == ownerId)
            .OrderBy(t => t.Status).ThenBy(t => t.Position).ThenBy(t => t.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<TaskItem>> ListOpenDueByAsync(string ownerId, DateOnly date, CancellationToken ct = default) =>
        await db.Tasks.Where(t => t.OwnerId == ownerId && t.Status != TaskItemStatus.Done && t.DueDate <= date
                && db.Projects.Any(p => p.Id == t.ProjectId && !p.IsArchived))
            .OrderBy(t => t.DueDate).ThenByDescending(t => t.Priority)
            .ToListAsync(ct);

    public void Add(TaskItem task) => db.Tasks.Add(task);

    public void Remove(TaskItem task) => db.Tasks.Remove(task);
}

internal sealed class UserPreferencesRepository(OrdoDbContext db) : IUserPreferencesRepository
{
    public Task<UserPreferences?> GetAsync(string ownerId, CancellationToken ct = default) =>
        db.Preferences.SingleOrDefaultAsync(p => p.OwnerId == ownerId, ct);

    public void Add(UserPreferences preferences) => db.Preferences.Add(preferences);
}
