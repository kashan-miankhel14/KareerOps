using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Development;

public static class DevelopmentEndpoints
{
    public static void MapDevelopmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/development").RequireAuthorization();
        group.MapPost("/bootstrap", BootstrapAsync);
    }

    private static async Task<IResult> BootstrapAsync(
        HttpContext httpContext,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (!AuthenticatedUser.TryGetUserId(httpContext.User, out var userId))
        {
            return Results.Unauthorized();
        }

        var existingWorkspace = await dbContext.WorkspaceMemberships
            .Include(membership => membership.Tenant)
            .Where(membership => membership.UserId == userId && membership.Status == MembershipStatus.Active)
            .OrderBy(membership => membership.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingWorkspace is not null)
        {
            return Results.Ok(ToSummary(existingWorkspace));
        }

        var workspace = new TenantWorkspace
        {
            Id = Guid.NewGuid(),
            Name = "Kashan Saeed's Career Studio"
        };
        var membership = new WorkspaceMembership
        {
            Id = Guid.NewGuid(),
            TenantId = workspace.Id,
            UserId = userId,
            Role = WorkspaceRole.Owner
        };
        dbContext.TenantWorkspaces.Add(workspace);
        dbContext.WorkspaceMemberships.Add(membership);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Created("/api/v1/workspaces/current", ToSummary(workspace, membership));
    }

    private static WorkspaceSummary ToSummary(WorkspaceMembership membership) =>
        ToSummary(membership.Tenant, membership);

    private static WorkspaceSummary ToSummary(TenantWorkspace workspace, WorkspaceMembership membership) =>
        new(workspace.Id, workspace.Name, membership.Role.ToString());
}
