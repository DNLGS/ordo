using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ordo.Application.Abstractions;
using Ordo.Infrastructure.Identity;
using Ordo.Infrastructure.Persistence;

namespace Ordo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, Func<IServiceProvider, string> connectionString)
    {
        // Also registers OrdoDbContext as scoped, which ASP.NET Core Identity needs.
        services.AddDbContextFactory<OrdoDbContext>((provider, options) => options.UseNpgsql(connectionString(provider)));
        services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();
        services.AddSingleton<RegistrationGate>();
        return services;
    }
}
