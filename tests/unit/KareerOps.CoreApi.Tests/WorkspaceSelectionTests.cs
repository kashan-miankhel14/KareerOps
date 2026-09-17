using KareerOps.CoreApi.Tenants;

namespace KareerOps.CoreApi.Tests;

public sealed class WorkspaceSelectionTests
{
    [Fact]
    public void TryParseAcceptsAValidWorkspaceIdentifier()
    {
        var workspaceId = Guid.NewGuid();

        var parsed = WorkspaceSelection.TryParse(workspaceId.ToString(), out var tenantId);

        Assert.True(parsed);
        Assert.Equal(workspaceId, tenantId);
    }

    [Fact]
    public void TryParseRejectsAnInvalidWorkspaceIdentifier()
    {
        var parsed = WorkspaceSelection.TryParse("not-a-guid", out _);

        Assert.False(parsed);
    }

    [Fact]
    public void IsAbsentOrValidRejectsMalformedWorkspaceIdentifier()
    {
        Assert.False(WorkspaceSelection.IsAbsentOrValid("not-a-guid"));
    }
}
