using Ordo.Domain.Common;
using Ordo.Domain.Tasks;

namespace Ordo.Domain.Tests;

public class TaskItemTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = new(2026, 12, 11);

    private static TaskItem NewTask() => TaskItem.Create("owner", Guid.NewGuid(), "Write spec", Now);

    [Fact]
    public void New_task_is_to_do_with_medium_priority()
    {
        var task = NewTask();

        Assert.Equal(TaskItemStatus.ToDo, task.Status);
        Assert.Equal(TaskPriority.Medium, task.Priority);
        Assert.Null(task.DueDate);
        Assert.Null(task.CompletedAt);
    }

    [Theory]
    [InlineData(" ", "task_title_required")]
    [InlineData(null, "task_title_too_long")]
    public void Title_is_required_and_limited_to_200(string? title, string code)
    {
        var error = Assert.Throws<DomainException>(() => NewTask().Rename(title ?? new string('a', 201), Now));
        Assert.Equal(code, error.Code);
    }

    [Fact]
    public void Description_longer_than_10000_is_rejected()
    {
        var error = Assert.Throws<DomainException>(() => NewTask().ChangeDescription(new string('a', 10001), Now));
        Assert.Equal("task_description_too_long", error.Code);
    }

    [Fact]
    public void Completion_date_exists_only_while_done()
    {
        var task = NewTask();

        task.MoveTo(TaskItemStatus.Done, Now);
        Assert.Equal(Now, task.CompletedAt);

        task.MoveTo(TaskItemStatus.Done, Now.AddDays(1));
        Assert.Equal(Now, task.CompletedAt);

        task.MoveTo(TaskItemStatus.InProgress, Now.AddDays(2));
        Assert.Null(task.CompletedAt);
    }

    [Fact]
    public void Unknown_status_and_priority_are_rejected()
    {
        Assert.Equal("task_status_invalid", Assert.Throws<DomainException>(() => NewTask().MoveTo((TaskItemStatus)9, Now)).Code);
        Assert.Equal("task_priority_invalid", Assert.Throws<DomainException>(() => NewTask().SetPriority((TaskPriority)9, Now)).Code);
    }

    [Fact]
    public void Task_is_overdue_only_when_past_due_and_not_done()
    {
        var task = NewTask();
        Assert.False(task.IsOverdue(Today));

        task.SetDueDate(Today, Now);
        Assert.False(task.IsOverdue(Today));

        task.SetDueDate(Today.AddDays(-1), Now);
        Assert.True(task.IsOverdue(Today));

        task.MoveTo(TaskItemStatus.Done, Now);
        Assert.False(task.IsOverdue(Today));
    }
}
