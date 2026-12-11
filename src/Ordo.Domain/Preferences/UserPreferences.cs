namespace Ordo.Domain.Preferences;

public sealed class UserPreferences
{
    private UserPreferences() { }

    public string OwnerId { get; private set; } = "";
    public Guid? LastOpenedProjectId { get; private set; }

    public static UserPreferences Create(string ownerId) => new() { OwnerId = ownerId };

    public void OpenedProject(Guid projectId) => LastOpenedProjectId = projectId;
}

public interface IUserPreferencesRepository
{
    Task<UserPreferences?> GetAsync(string ownerId, CancellationToken ct = default);
    void Add(UserPreferences preferences);
}
