using Ordo.Application.Abstractions;
using Ordo.Domain.Tasks;

namespace Ordo.Application.Tasks;

public sealed record TaskInput(string Title, string? Description, TaskItemStatus Status, TaskPriority Priority, DateOnly? DueDate);

public sealed record TaskDto(Guid Id, Guid ProjectId, string ProjectName, string Title, string? Description,
    TaskItemStatus Status, TaskPriority Priority, DateOnly? DueDate, int Position, bool IsOverdue);

public sealed record Agenda(IReadOnlyList<TaskDto> Overdue, IReadOnlyList<TaskDto> Today);

public sealed class TaskService(IUnitOfWorkFactory factory, ICurrentUser user, TimeProvider time)
{
    private DateOnly Today => DateOnly.FromDateTime(time.GetLocalNow().DateTime);

    public async Task<IReadOnlyList<TaskDto>> ListByProjectAsync(Guid projectId)
    {
        await using var uow = factory.Create();
        var ownerId = await user.GetIdAsync();
        var project = await uow.RequireProjectAsync(projectId, ownerId);
        var tasks = await uow.Tasks.ListByProjectAsync(projectId, ownerId);
        return [.. tasks.Select(t => ToDto(t, project.Name))];
    }

    public async Task<Agenda> GetAgendaAsync()
    {
        await using var uow = factory.Create();
        var ownerId = await user.GetIdAsync();
        var names = (await uow.Projects.ListAsync(ownerId, archived: false)).ToDictionary(p => p.Id, p => p.Name);
        var due = (await uow.Tasks.ListOpenDueByAsync(ownerId, Today))
            .Select(t => ToDto(t, names[t.ProjectId]))
            .ToList();
        return new Agenda([.. due.Where(t => t.IsOverdue)], [.. due.Where(t => !t.IsOverdue)]);
    }

    public async Task<TaskDto> CreateAsync(Guid projectId, TaskInput input)
    {
        await using var uow = factory.Create();
        var ownerId = await user.GetIdAsync();
        var project = await uow.RequireProjectAsync(projectId, ownerId);
        project.EnsureActive();

        var task = TaskItem.Create(ownerId, projectId, input.Title, time.GetUtcNow());
        Apply(task, input);
        task.PlaceAt(NextPosition(await uow.Tasks.ListByProjectAsync(projectId, ownerId), input.Status));
        uow.Tasks.Add(task);
        await uow.SaveChangesAsync();
        return ToDto(task, project.Name);
    }

    public Task UpdateAsync(Guid id, TaskInput input) => ChangeAsync(id, async (uow, task) =>
    {
        var previous = task.Status;
        var siblings = await uow.Tasks.ListByProjectAsync(task.ProjectId, task.OwnerId);
        Apply(task, input);
        if (task.Status != previous)
            task.PlaceAt(NextPosition(siblings.Where(t => t.Id != task.Id), task.Status));
    });

    /// <summary>Moves a task to a column; without an index it goes to the end.</summary>
    public Task MoveAsync(Guid id, TaskItemStatus status, int? index = null) => ChangeAsync(id, async (uow, task) =>
    {
        var column = (await uow.Tasks.ListByProjectAsync(task.ProjectId, task.OwnerId))
            .Where(t => t.Status == status && t.Id != task.Id)
            .OrderBy(t => t.Position)
            .ToList();
        task.MoveTo(status, time.GetUtcNow());
        column.Insert(Math.Clamp(index ?? column.Count, 0, column.Count), task);
        for (var position = 0; position < column.Count; position++)
            column[position].PlaceAt(position);
    });

    public Task DeleteAsync(Guid id) => ChangeAsync(id, (uow, task) =>
    {
        uow.Tasks.Remove(task);
        return Task.CompletedTask;
    });

    private async Task ChangeAsync(Guid id, Func<IUnitOfWork, TaskItem, Task> change)
    {
        await using var uow = factory.Create();
        var ownerId = await user.GetIdAsync();
        var task = await uow.RequireTaskAsync(id, ownerId);
        (await uow.RequireProjectAsync(task.ProjectId, ownerId)).EnsureActive();
        await change(uow, task);
        await uow.SaveChangesAsync();
    }

    private void Apply(TaskItem task, TaskInput input)
    {
        var now = time.GetUtcNow();
        task.Rename(input.Title, now);
        task.ChangeDescription(input.Description, now);
        task.SetPriority(input.Priority, now);
        task.SetDueDate(input.DueDate, now);
        task.MoveTo(input.Status, now);
    }

    private static int NextPosition(IEnumerable<TaskItem> tasks, TaskItemStatus status) =>
        tasks.Where(t => t.Status == status).Select(t => t.Position + 1).DefaultIfEmpty(0).Max();

    private TaskDto ToDto(TaskItem t, string projectName) => new(t.Id, t.ProjectId, projectName, t.Title,
        t.Description, t.Status, t.Priority, t.DueDate, t.Position, t.IsOverdue(Today));
}
