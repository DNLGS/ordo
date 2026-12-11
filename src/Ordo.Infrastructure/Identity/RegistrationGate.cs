using Microsoft.EntityFrameworkCore;
using Ordo.Infrastructure.Persistence;

namespace Ordo.Infrastructure.Identity;

/// <summary>Single-user system: an account can be created only while none exists (D-024).</summary>
public sealed class RegistrationGate(IDbContextFactory<OrdoDbContext> contexts)
{
    public async Task<bool> IsOpenAsync()
    {
        await using var db = await contexts.CreateDbContextAsync();
        return !await db.Users.AnyAsync();
    }
}
