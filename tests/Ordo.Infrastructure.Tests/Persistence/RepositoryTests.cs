using Ordo.Domain.Preferences;
using Ordo.Domain.Projects;
using Ordo.Domain.Tasks;
using Ordo.Infrastructure.Persistence;

namespace Ordo.Infrastructure.Tests;

public class RepositoryTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private static readonly DateTimeOffset Now = new(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = new(2026, 12, 11);
    private readonly UnitOfWorkFactory _factory = new(database);

    private async Task<(string Owner, Project Project)> SeedProjectAsync(string? owner = null)
    {
        owner ??= Guid.NewGuid().ToString();
        var project = Project.Create(owner, "Website", "d", Now);
        await using var uow = _factory.Create();
        uow.Projects.Add(project);
        await uow.SaveChangesAsync();
        return (owner, project);
    }

    private async Task AddAsync(params TaskItem[] tasks)
    {
        await using var uow = _factory.Create();
        foreach (var task in tasks) uow.Tasks.Add(task);
        await uow.SaveChangesAsync();
    }

    private static TaskItem NewTask(Project project, string title, DateOnly? due = null,
        TaskItemStatus status = TaskItemStatus.ToDo, int position = 0)
    {
        var task = TaskItem.Create(project.OwnerId, project.Id, title, Now);
        task.SetDueDate(due, Now);
        task.MoveTo(status, Now);
        task.PlaceAt(position);
        return task;
    }

    [Fact]
    public async Task Project_round_trips_and_is_invisible_to_other_owners()
    {
        var (owner, project) = await SeedProjectAsync();
        await using var uow = _factory.Create();

        var loaded = await uow.Projects.GetAsync(project.Id, owner);

        Assert.Equal(("Website", "d", Now), (loaded!.Name, loaded.Description, loaded.CreatedAt));
        Assert.Null(await uow.Projects.GetAsync(project.Id, "other"));
        Assert.Empty(await uow.Projects.ListAsync("other", archived: false));
        Assert.Single(await uow.Projects.ListAsync(owner, archived: false));
        Assert.Empty(await uow.Projects.ListAsync(owner, archived: true));
    }

    [Fact]
    public async Task Tasks_are_listed_by_column_order_and_filtered_by_owner()
    {
        var (owner, project) = await SeedProjectAsync();
        await AddAsync(
            NewTask(project, "second", position: 1),
            NewTask(project, "doing", status: TaskItemStatus.InProgress),
            NewTask(project, "first"));
        await using var uow = _factory.Create();

        var tasks = await uow.Tasks.ListByProjectAsync(project.Id, owner);

        Assert.Equal(["first", "second", "doing"], tasks.Select(t => t.Title));
        Assert.Empty(await uow.Tasks.ListByProjectAsync(project.Id, "other"));
        Assert.Null(await uow.Tasks.GetAsync(tasks[0].Id, "other"));
    }

    [Fact]
    public async Task Open_due_tasks_exclude_done_future_and_archived_projects()
    {
        var (owner, project) = await SeedProjectAsync();
        var (_, archived) = await SeedProjectAsync(owner);
        await AddAsync(
            NewTask(project, "late", Today.AddDays(-2)),
            NewTask(project, "today", Today),
            NewTask(project, "future", Today.AddDays(1)),
            NewTask(project, "done", Today, TaskItemStatus.Done),
            NewTask(project, "no date"),
            NewTask(archived, "archived", Today));
        await using (var uow = _factory.Create())
        {
            (await uow.Projects.GetAsync(archived.Id, owner))!.Archive(Now);
            await uow.SaveChangesAsync();
        }

        await using var query = _factory.Create();
        var due = await query.Tasks.ListOpenDueByAsync(owner, Today);

        Assert.Equal(["late", "today"], due.Select(t => t.Title));
    }

    [Fact]
    public async Task Preferences_are_stored_per_owner()
    {
        var (owner, project) = await SeedProjectAsync();
        await using (var uow = _factory.Create())
        {
            var preferences = UserPreferences.Create(owner);
            preferences.OpenedProject(project.Id);
            uow.Preferences.Add(preferences);
            await uow.SaveChangesAsync();
        }

        await using var query = _factory.Create();
        Assert.Equal(project.Id, (await query.Preferences.GetAsync(owner))!.LastOpenedProjectId);
        Assert.Null(await query.Preferences.GetAsync("other"));
    }
}
