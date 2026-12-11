using Ordo.Domain.Common;

namespace Ordo.Domain.Projects;

public sealed class Project
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 2000;

    private Project() { }

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public string OwnerId { get; private set; } = "";
    public string Name { get; private set; } = "";
    public string? Description { get; private set; }
    public bool IsArchived { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ArchivedAt { get; private set; }

    public static Project Create(string ownerId, string name, string? description, DateTimeOffset now)
    {
        var project = new Project { OwnerId = ownerId, CreatedAt = now };
        project.Rename(name);
        project.ChangeDescription(description);
        return project;
    }

    public void Rename(string name)
    {
        EnsureActive();
        Name = Text.Required(name, NameMaxLength, "project_name");
    }

    public void ChangeDescription(string? description)
    {
        EnsureActive();
        Description = Text.Optional(description, DescriptionMaxLength, "project_description");
    }

    public void Archive(DateTimeOffset now)
    {
        if (IsArchived) return;
        IsArchived = true;
        ArchivedAt = now;
    }

    public void Unarchive()
    {
        IsArchived = false;
        ArchivedAt = null;
    }

    public void EnsureActive()
    {
        if (IsArchived)
            throw new DomainException("project_archived", "An archived project is read-only.");
    }
}
