using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using KareerOps.CoreApi.Workflow;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Applications;

public static class ApprovalEndpoints
{
    public static void MapApprovalEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/approvals").RequireAuthorization();
        group.MapGet("/", ListAsync);
        group.MapPost("/{approvalId:guid}/approve", ApproveAsync);
        group.MapPost("/{approvalId:guid}/reject", RejectAsync);
    }

    private static async Task<IResult> ListAsync(HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var approvals = await dbContext.ApprovalRequests.AsNoTracking()
            .Where(request => request.TenantId == context.Workspace!.Id && request.OwnerUserId == context.UserId)
            .OrderByDescending(request => request.RequestedAt)
            .Select(request => new ApprovalRequestResponse(request.Id, request.ApplicationId, request.Type, request.Status, request.RequestedAt, request.ExpiresAt, request.DecidedAt))
            .ToListAsync(cancellationToken);
        return Results.Ok(approvals);
    }

    private static Task<IResult> ApproveAsync(Guid approvalId, ChangeApprovalStatusRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken) =>
        ChangeStatusAsync(approvalId, request, ApprovalRequestStatus.Approved, httpContext, workspaceResolver, dbContext, cancellationToken);

    private static Task<IResult> RejectAsync(Guid approvalId, ChangeApprovalStatusRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken) =>
        ChangeStatusAsync(approvalId, request, ApprovalRequestStatus.Rejected, httpContext, workspaceResolver, dbContext, cancellationToken);

    private static async Task<IResult> ChangeStatusAsync(Guid approvalId, ChangeApprovalStatusRequest request, ApprovalRequestStatus newStatus, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Length > 2000) return Results.BadRequest(new { detail = "Reason is required and has a 2000-character limit." });
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var approval = await dbContext.ApprovalRequests.AsNoTracking().SingleOrDefaultAsync(item => item.Id == approvalId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId, cancellationToken);
        if (approval is null) return Results.NotFound();
        if (approval.Status != ApprovalRequestStatus.Pending) return Results.Conflict(new { detail = $"Only pending approvals can be {newStatus.ToString().ToLowerInvariant()}." });
        var now = DateTimeOffset.UtcNow;
        if (approval.ExpiresAt <= now)
        {
            var expired = await dbContext.ApprovalRequests.Where(item => item.Id == approval.Id && item.Status == ApprovalRequestStatus.Pending).ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.Status, ApprovalRequestStatus.Expired)
                .SetProperty(item => item.DecidedAt, now), cancellationToken);
            if (expired == 0) return Results.Conflict(new { detail = "This approval is no longer pending." });
            dbContext.ApprovalDecisions.Add(new ApprovalDecision { Id = Guid.NewGuid(), ApprovalRequestId = approval.Id, PreviousStatus = ApprovalRequestStatus.Pending, NewStatus = ApprovalRequestStatus.Expired, ActorUserId = context.UserId, Reason = "Approval expired before a candidate decision.", OccurredAt = now });
            dbContext.OutboxMessages.Add(OutboxMessageFactory.Create(
                context.Workspace!.Id,
                context.UserId,
                "kareerops.approval.expired.v1",
                "approval-service",
                new { approvalRequestId = approval.Id, applicationId = approval.ApplicationId },
                correlationId: approval.ApplicationId,
                occurredAt: now));
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Conflict(new { detail = "This approval has expired." });
        }
        var changed = await dbContext.ApprovalRequests.Where(item => item.Id == approval.Id && item.Status == ApprovalRequestStatus.Pending).ExecuteUpdateAsync(setters => setters
            .SetProperty(item => item.Status, newStatus)
            .SetProperty(item => item.DecidedAt, now), cancellationToken);
        if (changed == 0) return Results.Conflict(new { detail = "This approval is no longer pending." });
        dbContext.ApprovalDecisions.Add(new ApprovalDecision { Id = Guid.NewGuid(), ApprovalRequestId = approval.Id, PreviousStatus = ApprovalRequestStatus.Pending, NewStatus = newStatus, ActorUserId = context.UserId, Reason = request.Reason.Trim(), OccurredAt = now });
        dbContext.OutboxMessages.Add(OutboxMessageFactory.Create(
            context.Workspace!.Id,
            context.UserId,
            newStatus == ApprovalRequestStatus.Approved ? "kareerops.approval.approved.v1" : "kareerops.approval.rejected.v1",
            "approval-service",
            new { approvalRequestId = approval.Id, applicationId = approval.ApplicationId, status = newStatus.ToString(), reason = request.Reason.Trim() },
            correlationId: approval.ApplicationId,
            occurredAt: now));
        dbContext.NotificationRequests.Add(OutboxMessageFactory.CreateNotification(
            context.Workspace!.Id,
            context.UserId,
            newStatus == ApprovalRequestStatus.Approved ? "application.approval-approved" : "application.approval-rejected",
            newStatus == ApprovalRequestStatus.Approved ? "Application approved" : "Application approval rejected",
            newStatus == ApprovalRequestStatus.Approved ? "The prepared application package is approved for external submission." : "The prepared application package was rejected and was not submitted.",
            approval.ApplicationId,
            "application",
            createdAt: now));
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(new ApprovalRequestResponse(approval.Id, approval.ApplicationId, approval.Type, newStatus, approval.RequestedAt, approval.ExpiresAt, now));
    }
}

public sealed record ChangeApprovalStatusRequest(string Reason);
