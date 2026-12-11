using Ordo.Domain.Preferences;
using Ordo.Domain.Projects;
using Ordo.Domain.Tasks;

namespace Ordo.Application.Abstractions;

public interface IUnitOfWork : IAsyncDisposable
{
    IProjectRepository Projects { get; }
    ITaskItemRepository Tasks { get; }
    IUserPreferencesRepository Preferences { get; }
    Task SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>One unit of work per use case, so a long-lived Blazor circuit never reuses a DbContext.</summary>
public interface IUnitOfWorkFactory
{
    IUnitOfWork Create();
}

public interface ICurrentUser
{
    Task<string> GetIdAsync();
}
