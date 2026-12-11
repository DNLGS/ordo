using Ordo.Application.Tasks;
using Ordo.Domain.Common;
using Ordo.Domain.Tasks;

namespace Ordo.Application.Tests;

public class TaskServiceTests
{
    private readonly World _world = new();

    private async Task<Guid> ProjectAsync(string name = "Website") => (await _world.Projects.CreateAsync(name, null)).Id;

    private async Task<string[]> TitlesAsync(Guid projectId, TaskItemStatus status) =>
        [.. (await _world.Tasks.ListByProjectAsync(projectId)).Where(t => t.Status == status).Select(t => t.Title)];

    private static TaskInput Input(string title, TaskItemStatus status = TaskItemStatus.ToDo, DateOnly? due = null) =>
        new(title, null, status, TaskPriority.Medium, due);

    [Fact]
    public async Task New_tasks_go_to_the_end_of_to_do()
    {
        var project = await ProjectAsync();

        await _world.Tasks.CreateAsync(project, Input("A"));
        await _world.Tasks.CreateAsync(project, Input("B"));

        Assert.Equal(["A", "B"], await TitlesAsync(project, TaskItemStatus.ToDo));
    }

    [Fact]
    public async Task Update_changes_all_fields_and_completes_when_done()
    {
        var project = await ProjectAsync();
        var task = await _world.Tasks.CreateAsync(project, Input("A"));

        await _world.Tasks.UpdateAsync(task.Id, new("B", "details", TaskItemStatus.Done, TaskPriority.Urgent, World.Today));

        var saved = _world.AllTasks.Single();
        Assert.Equal(("B", "details", TaskPriority.Urgent, World.Today), (saved.Title, saved.Description, saved.Priority, saved.DueDate!.Value));
        Assert.NotNull(saved.CompletedAt);
    }

    [Theory]
    [InlineData(0, "C,A,B")]
    [InlineData(1, "A,C,B")]
    [InlineData(99, "A,B,C")]
    public async Task Move_places_task_at_the_requested_index(int index, string expected)
    {
        var project = await ProjectAsync();
        await _world.Tasks.CreateAsync(project, Input("A"));
        await _world.Tasks.CreateAsync(project, Input("B"));
        var c = await _world.Tasks.CreateAsync(project, Input("C"));

        await _world.Tasks.MoveAsync(c.Id, TaskItemStatus.ToDo, index);

        Assert.Equal(expected.Split(','), await TitlesAsync(project, TaskItemStatus.ToDo));
    }

    [Fact]
    public async Task Move_to_another_column_without_index_appends()
    {
        var project = await ProjectAsync();
        var a = await _world.Tasks.CreateAsync(project, Input("A"));
        await _world.Tasks.CreateAsync(project, Input("B", TaskItemStatus.Done));

        await _world.Tasks.MoveAsync(a.Id, TaskItemStatus.Done);

        Assert.Equal(["B", "A"], await TitlesAsync(project, TaskItemStatus.Done));
        Assert.Empty(await TitlesAsync(project, TaskItemStatus.ToDo));
    }

    [Fact]
    public async Task Tasks_of_archived_project_are_read_only()
    {
        var project = await ProjectAsync();
        var task = await _world.Tasks.CreateAsync(project, Input("A"));
        await _world.Projects.ArchiveAsync(project);

        foreach (var change in new Func<Task>[]
        {
            () => _world.Tasks.CreateAsync(project, Input("B")),
            () => _world.Tasks.UpdateAsync(task.Id, Input("B")),
            () => _world.Tasks.MoveAsync(task.Id, TaskItemStatus.Done),
            () => _world.Tasks.DeleteAsync(task.Id),
        })
            Assert.Equal("project_archived", (await Assert.ThrowsAsync<DomainException>(change)).Code);

        Assert.Equal("A", _world.AllTasks.Single().Title);
    }

    [Fact]
    public async Task Delete_removes_only_own_task()
    {
        var project = await ProjectAsync();
        var task = await _world.Tasks.CreateAsync(project, Input("A"));

        _world.UserId = "intruder";
        Assert.Equal("not_found", (await Assert.ThrowsAsync<DomainException>(() => _world.Tasks.DeleteAsync(task.Id))).Code);

        _world.UserId = "me";
        await _world.Tasks.DeleteAsync(task.Id);
        Assert.Empty(_world.AllTasks);
    }

    [Fact]
    public async Task Agenda_splits_overdue_and_today_of_active_projects()
    {
        var active = await ProjectAsync();
        var archived = await ProjectAsync("Old");
        await _world.Tasks.CreateAsync(active, Input("late", due: World.Today.AddDays(-1)));
        await _world.Tasks.CreateAsync(active, Input("today", due: World.Today));
        await _world.Tasks.CreateAsync(active, Input("tomorrow", due: World.Today.AddDays(1)));
        await _world.Tasks.CreateAsync(active, Input("done", TaskItemStatus.Done, World.Today));
        await _world.Tasks.CreateAsync(archived, Input("hidden", due: World.Today));
        await _world.Projects.ArchiveAsync(archived);

        var agenda = await _world.Tasks.GetAgendaAsync();

        Assert.Equal("late", agenda.Overdue.Single().Title);
        Assert.Equal("today", agenda.Today.Single().Title);
        Assert.Equal("Website", agenda.Today.Single().ProjectName);
    }
}
