using Microsoft.EntityFrameworkCore;
using Ordo.Application.Abstractions;
using Ordo.Domain.Preferences;
using Ordo.Domain.Projects;
using Ordo.Domain.Tasks;

namespace Ordo.Infrastructure.Persistence;

public sealed class UnitOfWorkFactory(IDbContextFactory<OrdoDbContext> contexts) : IUnitOfWorkFactory
{
    public IUnitOfWork Create() => new UnitOfWork(contexts.CreateDbContext());

    private sealed class UnitOfWork(OrdoDbContext db) : IUnitOfWork
    {
        public IProjectRepository Projects { get; } = new ProjectRepository(db);
        public ITaskItemRepository Tasks { get; } = new TaskItemRepository(db);
        public IUserPreferencesRepository Preferences { get; } = new UserPreferencesRepository(db);

        public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);

        public ValueTask DisposeAsync() => db.DisposeAsync();
    }
}
