using Ordo.Domain.Common;
using Ordo.Domain.Projects;
using Ordo.Domain.Tasks;

namespace Ordo.Application.Abstractions;

internal static class Lookups
{
    public static async Task<Project> RequireProjectAsync(this IUnitOfWork uow, Guid id, string ownerId) =>
        await uow.Projects.GetAsync(id, ownerId) ?? throw NotFound();

    public static async Task<TaskItem> RequireTaskAsync(this IUnitOfWork uow, Guid id, string ownerId) =>
        await uow.Tasks.GetAsync(id, ownerId) ?? throw NotFound();

    private static DomainException NotFound() => new("not_found", "The item does not exist.");
}
