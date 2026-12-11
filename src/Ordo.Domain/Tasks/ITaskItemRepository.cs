namespace Ordo.Domain.Tasks;

public interface ITaskItemRepository
{
    Task<TaskItem?> GetAsync(Guid id, string ownerId, CancellationToken ct = default);

    /// <summary>Tasks of a project ordered by status and position.</summary>
    Task<IReadOnlyList<TaskItem>> ListByProjectAsync(Guid projectId, string ownerId, CancellationToken ct = default);

    /// <summary>Not-done tasks of active projects due on or before <paramref name="date"/>.</summary>
    Task<IReadOnlyList<TaskItem>> ListOpenDueByAsync(string ownerId, DateOnly date, CancellationToken ct = default);

    void Add(TaskItem task);
    void Remove(TaskItem task);
}
