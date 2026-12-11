using Ordo.Application.Abstractions;
using Ordo.Domain.Preferences;
using Ordo.Domain.Projects;

namespace Ordo.Application.Projects;

public sealed record ProjectDto(Guid Id, string Name, string? Description, bool IsArchived);

public sealed class ProjectService(IUnitOfWorkFactory factory, ICurrentUser user, TimeProvider time)
{
    public async Task<IReadOnlyList<ProjectDto>> ListAsync(bool archived)
    {
        await using var uow = factory.Create();
        var projects = await uow.Projects.ListAsync(await user.GetIdAsync(), archived);
        return [.. projects.Select(ToDto)];
    }

    public async Task<ProjectDto> GetAsync(Guid id)
    {
        await using var uow = factory.Create();
        return ToDto(await uow.RequireProjectAsync(id, await user.GetIdAsync()));
    }

    public async Task<ProjectDto> CreateAsync(string name, string? description)
    {
        await using var uow = factory.Create();
        var project = Project.Create(await user.GetIdAsync(), name, description, time.GetUtcNow());
        uow.Projects.Add(project);
        await uow.SaveChangesAsync();
        return ToDto(project);
    }

    public Task UpdateAsync(Guid id, string name, string? description) => ChangeAsync(id, project =>
    {
        project.Rename(name);
        project.ChangeDescription(description);
    });

    public Task ArchiveAsync(Guid id) => ChangeAsync(id, project => project.Archive(time.GetUtcNow()));

    public Task UnarchiveAsync(Guid id) => ChangeAsync(id, project => project.Unarchive());

    /// <summary>Remembers the project so the home page can link back to its board.</summary>
    public async Task MarkOpenedAsync(Guid id)
    {
        await using var uow = factory.Create();
        var ownerId = await user.GetIdAsync();
        await uow.RequireProjectAsync(id, ownerId);
        var preferences = await uow.Preferences.GetAsync(ownerId);
        if (preferences is null)
            uow.Preferences.Add(preferences = UserPreferences.Create(ownerId));
        preferences.OpenedProject(id);
        await uow.SaveChangesAsync();
    }

    public async Task<ProjectDto?> GetLastOpenedAsync()
    {
        await using var uow = factory.Create();
        var ownerId = await user.GetIdAsync();
        var preferences = await uow.Preferences.GetAsync(ownerId);
        if (preferences?.LastOpenedProjectId is not { } id) return null;
        var project = await uow.Projects.GetAsync(id, ownerId);
        return project is { IsArchived: false } ? ToDto(project) : null;
    }

    private async Task ChangeAsync(Guid id, Action<Project> change)
    {
        await using var uow = factory.Create();
        change(await uow.RequireProjectAsync(id, await user.GetIdAsync()));
        await uow.SaveChangesAsync();
    }

    private static ProjectDto ToDto(Project p) => new(p.Id, p.Name, p.Description, p.IsArchived);
}
