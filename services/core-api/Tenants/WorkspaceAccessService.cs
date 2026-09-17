using KareerOps.CoreApi.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Tenants;

public sealed class WorkspaceAccessService(KareerOpsDbContext dbContext)
{
    public async Task<WorkspaceSummary?> GetCurrentWorkspaceAsync(
        Guid userId,
        string? selectedWorkspace,
        CancellationToken cancellationToken)
    {
        var memberships = dbContext.WorkspaceMemberships
            .AsNoTracking()
            .Where(membership => membership.UserId == userId && membership.Status == MembershipStatus.Active);

        if (WorkspaceSelection.TryParse(selectedWorkspace, out var selectedTenantId))
        {
            memberships = memberships.Where(membership => membership.TenantId == selectedTenantId);
        }

        return await memberships
            .OrderBy(membership => membership.CreatedAt)
            .Select(membership => new WorkspaceSummary(
                membership.TenantId,
                membership.Tenant.Name,
                membership.Role.ToString()))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

public sealed record WorkspaceSummary(Guid Id, string Name, string Role);
