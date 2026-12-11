using Ordo.Domain.Common;

namespace Ordo.Domain.Tasks;

public enum TaskItemStatus : short { ToDo = 0, InProgress = 1, Done = 2 }

public enum TaskPriority : short { Low = 0, Medium = 1, High = 2, Urgent = 3 }

public sealed class TaskItem
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 10000;

    private TaskItem() { }

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public string OwnerId { get; private set; } = "";
    public Guid ProjectId { get; private set; }
    public string Title { get; private set; } = "";
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; } = TaskItemStatus.ToDo;
    public TaskPriority Priority { get; private set; } = TaskPriority.Medium;
    public DateOnly? DueDate { get; private set; }

    /// <summary>Order inside the status column of the project.</summary>
    public int Position { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public static TaskItem Create(string ownerId, Guid projectId, string title, DateTimeOffset now)
    {
        var task = new TaskItem { OwnerId = ownerId, ProjectId = projectId, CreatedAt = now };
        task.Rename(title, now);
        return task;
    }

    public void Rename(string title, DateTimeOffset now)
    {
        Title = Text.Required(title, TitleMaxLength, "task_title");
        UpdatedAt = now;
    }

    public void ChangeDescription(string? description, DateTimeOffset now)
    {
        Description = Text.Optional(description, DescriptionMaxLength, "task_description");
        UpdatedAt = now;
    }

    public void SetPriority(TaskPriority priority, DateTimeOffset now)
    {
        if (!Enum.IsDefined(priority))
            throw new DomainException("task_priority_invalid", "Unknown task priority.");
        Priority = priority;
        UpdatedAt = now;
    }

    public void SetDueDate(DateOnly? dueDate, DateTimeOffset now)
    {
        DueDate = dueDate;
        UpdatedAt = now;
    }

    public void MoveTo(TaskItemStatus status, DateTimeOffset now)
    {
        if (!Enum.IsDefined(status))
            throw new DomainException("task_status_invalid", "Unknown task status.");
        CompletedAt = status == TaskItemStatus.Done ? CompletedAt ?? now : null;
        Status = status;
        UpdatedAt = now;
    }

    public void PlaceAt(int position) => Position = position;

    public bool IsOverdue(DateOnly today) => Status != TaskItemStatus.Done && DueDate < today;
}
