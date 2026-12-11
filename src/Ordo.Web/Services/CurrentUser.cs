using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Ordo.Application.Abstractions;

namespace Ordo.Web.Services;

public sealed class CurrentUser(AuthenticationStateProvider authentication) : ICurrentUser
{
    public async Task<string> GetIdAsync() =>
        (await authentication.GetAuthenticationStateAsync()).User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("There is no authenticated user.");
}
