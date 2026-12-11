using Ordo.Domain.Common;
using Ordo.Domain.Projects;

namespace Ordo.Domain.Tests;

public class ProjectTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);

    private static Project NewProject() => Project.Create("owner", "Website", null, Now);

    [Fact]
    public void Create_trims_name_and_starts_active()
    {
        var project = Project.Create("owner", "  Website  ", "  ", Now);

        Assert.Equal("Website", project.Name);
        Assert.Null(project.Description);
        Assert.Equal("owner", project.OwnerId);
        Assert.False(project.IsArchived);
        Assert.NotEqual(Guid.Empty, project.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_blank_name(string name)
    {
        var error = Assert.Throws<DomainException>(() => Project.Create("owner", name, null, Now));
        Assert.Equal("project_name_required", error.Code);
    }

    [Fact]
    public void Name_longer_than_100_is_rejected()
    {
        Assert.Equal(100, Project.Create("owner", new string('a', 100), null, Now).Name.Length);
        var error = Assert.Throws<DomainException>(() => NewProject().Rename(new string('a', 101)));
        Assert.Equal("project_name_too_long", error.Code);
    }

    [Fact]
    public void Description_longer_than_2000_is_rejected()
    {
        var error = Assert.Throws<DomainException>(() => NewProject().ChangeDescription(new string('a', 2001)));
        Assert.Equal("project_description_too_long", error.Code);
    }

    [Fact]
    public void Archived_project_is_read_only_until_unarchived()
    {
        var project = NewProject();
        project.Archive(Now);

        Assert.True(project.IsArchived);
        Assert.Equal(Now, project.ArchivedAt);
        Assert.Equal("project_archived", Assert.Throws<DomainException>(() => project.Rename("x")).Code);
        Assert.Equal("project_archived", Assert.Throws<DomainException>(() => project.ChangeDescription("x")).Code);

        project.Unarchive();
        project.Rename("Site");

        Assert.False(project.IsArchived);
        Assert.Null(project.ArchivedAt);
        Assert.Equal("Site", project.Name);
    }
}
