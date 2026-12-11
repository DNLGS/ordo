namespace Ordo.Domain.Projects;

public interface IProjectRepository
{
    Task<Project?> GetAsync(Guid id, string ownerId, CancellationToken ct = default);
    Task<IReadOnlyList<Project>> ListAsync(string ownerId, bool archived, CancellationToken ct = default);
    void Add(Project project);
}
