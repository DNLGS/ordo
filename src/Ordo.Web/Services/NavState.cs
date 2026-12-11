namespace Ordo.Web.Services;

/// <summary>Lets pages tell the sidebar that the project list changed.</summary>
public sealed class NavState
{
    public event Func<Task>? ProjectsChanged;

    public Task NotifyProjectsChangedAsync() => ProjectsChanged?.Invoke() ?? Task.CompletedTask;
}
