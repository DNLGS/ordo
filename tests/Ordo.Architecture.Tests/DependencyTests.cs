using System.Reflection;

namespace Ordo.Architecture.Tests;

public class DependencyTests
{
    private static string[] References(string assembly) =>
        [.. Assembly.Load(assembly).GetReferencedAssemblies().Select(a => a.Name!)];

    private static bool IsFramework(string name) =>
        name.StartsWith("Microsoft.EntityFrameworkCore") || name.StartsWith("Microsoft.AspNetCore")
        || name.StartsWith("Npgsql") || name.StartsWith("MailKit") || name.StartsWith("MudBlazor");

    [Fact]
    public void Domain_depends_on_no_other_layer_or_infrastructure_package()
    {
        Assert.DoesNotContain(References("Ordo.Domain"), n => n.StartsWith("Ordo.") || IsFramework(n));
    }

    [Fact]
    public void Application_depends_only_on_domain()
    {
        Assert.DoesNotContain(References("Ordo.Application"), n => (n.StartsWith("Ordo.") && n != "Ordo.Domain") || IsFramework(n));
    }
}
