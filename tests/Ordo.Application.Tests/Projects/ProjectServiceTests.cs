using Ordo.Domain.Common;

namespace Ordo.Application.Tests;

public class ProjectServiceTests
{
    private readonly World _world = new();

    [Fact]
    public async Task Create_stores_project_of_current_user()
    {
        var created = await _world.Projects.CreateAsync("Website", "New site");

        Assert.Equal("me", _world.AllProjects.Single().OwnerId);
        Assert.Equal(created, (await _world.Projects.ListAsync(archived: false)).Single());
        Assert.Equal(1, _world.Saves);
    }

    [Fact]
    public async Task Invalid_name_saves_nothing()
    {
        await Assert.ThrowsAsync<DomainException>(() => _world.Projects.CreateAsync(" ", null));

        Assert.Empty(_world.AllProjects);
        Assert.Equal(0, _world.Saves);
    }

    [Fact]
    public async Task Update_changes_name_and_description()
    {
        var project = await _world.Projects.CreateAsync("Website", null);

        await _world.Projects.UpdateAsync(project.Id, "Site", "v2");

        var updated = await _world.Projects.GetAsync(project.Id);
        Assert.Equal(("Site", "v2"), (updated.Name, updated.Description));
    }

    [Fact]
    public async Task Archive_and_unarchive_move_between_lists()
    {
        var project = await _world.Projects.CreateAsync("Website", null);

        await _world.Projects.ArchiveAsync(project.Id);
        Assert.Empty(await _world.Projects.ListAsync(archived: false));
        Assert.Single(await _world.Projects.ListAsync(archived: true));

        await _world.Projects.UnarchiveAsync(project.Id);
        Assert.Single(await _world.Projects.ListAsync(archived: false));
    }

    [Fact]
    public async Task Another_users_project_is_not_found()
    {
        var project = await _world.Projects.CreateAsync("Website", null);
        _world.UserId = "intruder";

        var error = await Assert.ThrowsAsync<DomainException>(() => _world.Projects.ArchiveAsync(project.Id));
        Assert.Equal("not_found", error.Code);
        Assert.Empty(await _world.Projects.ListAsync(archived: false));
    }

    [Fact]
    public async Task Last_opened_project_is_remembered_and_ignored_once_archived()
    {
        var project = await _world.Projects.CreateAsync("Website", null);
        Assert.Null(await _world.Projects.GetLastOpenedAsync());

        await _world.Projects.MarkOpenedAsync(project.Id);
        Assert.Equal(project.Id, (await _world.Projects.GetLastOpenedAsync())!.Id);

        await _world.Projects.ArchiveAsync(project.Id);
        Assert.Null(await _world.Projects.GetLastOpenedAsync());
    }
}
