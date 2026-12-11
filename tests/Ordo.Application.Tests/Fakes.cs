using Microsoft.Extensions.Time.Testing;
using Ordo.Application.Abstractions;
using Ordo.Application.Projects;
using Ordo.Application.Tasks;
using Ordo.Domain.Preferences;
using Ordo.Domain.Projects;
using Ordo.Domain.Tasks;

namespace Ordo.Application.Tests;

/// <summary>In-memory persistence and a fixed clock shared by the service tests.</summary>
public sealed class World : IUnitOfWork, IUnitOfWorkFactory, ICurrentUser,
    IProjectRepository, ITaskItemRepository, IUserPreferencesRepository
{
    public static readonly DateOnly Today = new(2026, 12, 11);

    public List<Project> AllProjects { get; } = [];
    public List<TaskItem> AllTasks { get; } = [];
    public List<UserPreferences> AllPreferences { get; } = [];
    public string UserId { get; set; } = "me";
    public int Saves { get; private set; }
    public FakeTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero));

    public ProjectService Projects => new(this, this, Clock);
    public TaskService Tasks => new(this, this, Clock);

    public IUnitOfWork Create() => this;
    public Task<string> GetIdAsync() => Task.FromResult(UserId);

    IProjectRepository IUnitOfWork.Projects => this;
    ITaskItemRepository IUnitOfWork.Tasks => this;
    IUserPreferencesRepository IUnitOfWork.Preferences => this;
    public Task SaveChangesAsync(CancellationToken ct = default) { Saves++; return Task.CompletedTask; }
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    Task<Project?> IProjectRepository.GetAsync(Guid id, string ownerId, CancellationToken ct) =>
        Task.FromResult(AllProjects.SingleOrDefault(p => p.Id == id && p.OwnerId == ownerId));

    Task<IReadOnlyList<Project>> IProjectRepository.ListAsync(string ownerId, bool archived, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Project>>([.. AllProjects.Where(p => p.OwnerId == ownerId && p.IsArchived == archived).OrderBy(p => p.Name)]);

    void IProjectRepository.Add(Project project) => AllProjects.Add(project);

    Task<TaskItem?> ITaskItemRepository.GetAsync(Guid id, string ownerId, CancellationToken ct) =>
        Task.FromResult(AllTasks.SingleOrDefault(t => t.Id == id && t.OwnerId == ownerId));

    Task<IReadOnlyList<TaskItem>> ITaskItemRepository.ListByProjectAsync(Guid projectId, string ownerId, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<TaskItem>>([.. AllTasks.Where(t => t.ProjectId == projectId && t.OwnerId == ownerId).OrderBy(t => t.Status).ThenBy(t => t.Position)]);

    Task<IReadOnlyList<TaskItem>> ITaskItemRepository.ListOpenDueByAsync(string ownerId, DateOnly date, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<TaskItem>>([.. AllTasks.Where(t => t.OwnerId == ownerId && t.Status != TaskItemStatus.Done && t.DueDate <= date
            && AllProjects.Any(p => p.Id == t.ProjectId && !p.IsArchived)).OrderBy(t => t.DueDate)]);

    void ITaskItemRepository.Add(TaskItem task) => AllTasks.Add(task);
    void ITaskItemRepository.Remove(TaskItem task) => AllTasks.Remove(task);

    Task<UserPreferences?> IUserPreferencesRepository.GetAsync(string ownerId, CancellationToken ct) =>
        Task.FromResult(AllPreferences.SingleOrDefault(p => p.OwnerId == ownerId));

    void IUserPreferencesRepository.Add(UserPreferences preferences) => AllPreferences.Add(preferences);
}
