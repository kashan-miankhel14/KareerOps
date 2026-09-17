namespace KareerOps.CoreApi.Tenants;

public sealed class ActiveWorkspaceResolver(WorkspaceAccessService workspaceAccess)
{
    public async Task<ActiveWorkspaceContext> ResolveAsync(HttpContext httpContext, CancellationToken cancellationToken)
    {
        if (!AuthenticatedUser.TryGetUserId(httpContext.User, out var userId))
        {
            return new ActiveWorkspaceContext(userId, null, Results.Unauthorized());
        }

        var selectedWorkspace = httpContext.Request.Headers[WorkspaceSelection.HeaderName].FirstOrDefault();
        if (!WorkspaceSelection.IsAbsentOrValid(selectedWorkspace))
        {
            return new ActiveWorkspaceContext(
                userId,
                null,
                Results.BadRequest(new { detail = $"{WorkspaceSelection.HeaderName} must be a valid workspace identifier." }));
        }

        var workspace = await workspaceAccess.GetCurrentWorkspaceAsync(userId, selectedWorkspace, cancellationToken);
        return workspace is null
            ? new ActiveWorkspaceContext(userId, null, Results.Forbid())
            : new ActiveWorkspaceContext(userId, workspace, null);
    }
}

public sealed record ActiveWorkspaceContext(Guid UserId, WorkspaceSummary? Workspace, IResult? Error);
