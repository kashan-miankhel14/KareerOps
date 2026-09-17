using KareerOps.CoreApi.Opportunities;
using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Resumes;
using KareerOps.CoreApi.Tenants;
using KareerOps.CoreApi.Workflow;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Applications;

public static class ApplicationEndpoints
{
    public static void MapApplicationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/v1/opportunities").RequireAuthorization().MapPost("/{opportunityId:guid}/prepare-application", PrepareAsync);
        var group = endpoints.MapGroup("/api/v1/applications").RequireAuthorization();
        group.MapGet("/", ListAsync);
        group.MapGet("/{applicationId:guid}", GetAsync);
        group.MapPost("/{applicationId:guid}/transition", TransitionAsync);
    }

    private static async Task<IResult> PrepareAsync(Guid opportunityId, PrepareApplicationRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var opportunity = await dbContext.Opportunities.SingleOrDefaultAsync(item => item.Id == opportunityId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId, cancellationToken);
        if (opportunity is null) return Results.NotFound();
        var resume = await dbContext.ResumeVersions.AsNoTracking().SingleOrDefaultAsync(version => version.Id == request.ResumeVersionId && version.TenantId == context.Workspace!.Id && version.OwnerUserId == context.UserId, cancellationToken);
        if (resume is null) return Results.BadRequest(new { detail = "ResumeVersionId must identify a resume version owned by the active workspace." });
        var hasActiveApplication = await dbContext.CareerApplications.AnyAsync(application => application.OpportunityId == opportunity.Id && application.TenantId == context.Workspace!.Id && application.OwnerUserId == context.UserId && application.Status != ApplicationStatus.Rejected && application.Status != ApplicationStatus.Withdrawn && application.Status != ApplicationStatus.Closed, cancellationToken);
        if (hasActiveApplication) return Results.Conflict(new { detail = "An active application already exists for this opportunity. Update its state instead of preparing a duplicate." });

        var now = DateTimeOffset.UtcNow;
        var application = new CareerApplication { Id = Guid.NewGuid(), TenantId = context.Workspace!.Id, OwnerUserId = context.UserId, OpportunityId = opportunity.Id, ResumeVersionId = resume.Id, CreatedAt = now, UpdatedAt = now };
        var approval = new ApprovalRequest
        {
            Id = Guid.NewGuid(), TenantId = context.Workspace!.Id, OwnerUserId = context.UserId, ApplicationId = application.Id,
            Type = ApprovalRequestType.SubmitApplication, TargetFingerprint = ApplicationWorkflowPolicy.CreateFingerprint(application, opportunity), RequestedAt = now, ExpiresAt = now.AddDays(7)
        };
        application.StateHistory.Add(new ApplicationStateHistory
        {
            Id = Guid.NewGuid(), TenantId = context.Workspace!.Id, ApplicationId = application.Id, PreviousStatus = null, NewStatus = ApplicationStatus.AwaitingApproval,
            Reason = "Application package prepared; candidate approval is required before recording a submission.", Source = ApplicationTransitionSource.User, ActorUserId = context.UserId, ApprovalRequestId = approval.Id, OccurredAt = now
        });
        approval.Decisions.Add(new ApprovalDecision
        {
            Id = Guid.NewGuid(), ApprovalRequestId = approval.Id, PreviousStatus = ApprovalRequestStatus.Pending, NewStatus = ApprovalRequestStatus.Pending,
            ActorUserId = context.UserId, Reason = "Application submission approval requested.", OccurredAt = now
        });
        dbContext.CareerApplications.Add(application);
        dbContext.ApprovalRequests.Add(approval);
        dbContext.OutboxMessages.Add(OutboxMessageFactory.Create(
            context.Workspace!.Id,
            context.UserId,
            "kareerops.application.approval-requested.v1",
            "application-service",
            new { applicationId = application.Id, opportunityId = opportunity.Id, resumeVersionId = resume.Id, approvalRequestId = approval.Id },
            correlationId: application.Id,
            occurredAt: now));
        dbContext.NotificationRequests.Add(OutboxMessageFactory.CreateNotification(
            context.Workspace.Id,
            context.UserId,
            "application.approval-requested",
            "Application ready for approval",
            "Review the prepared application package before recording an external submission.",
            application.Id,
            "application",
            createdAt: now));
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Created($"/api/v1/applications/{application.Id}", new PreparedApplicationResponse(ToResponse(application), ToResponse(approval)));
    }

    private static async Task<IResult> ListAsync(HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var applications = await dbContext.CareerApplications.AsNoTracking()
            .Where(application => application.TenantId == context.Workspace!.Id && application.OwnerUserId == context.UserId)
            .OrderByDescending(application => application.UpdatedAt)
            .Select(application => new ApplicationResponse(application.Id, application.OpportunityId, application.ResumeVersionId, application.Status, application.CreatedAt, application.UpdatedAt, application.AppliedAt))
            .ToListAsync(cancellationToken);
        return Results.Ok(applications);
    }

    private static async Task<IResult> GetAsync(Guid applicationId, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var application = await dbContext.CareerApplications.AsNoTracking().Include(application => application.StateHistory)
            .SingleOrDefaultAsync(application => application.Id == applicationId && application.TenantId == context.Workspace!.Id && application.OwnerUserId == context.UserId, cancellationToken);
        if (application is null) return Results.NotFound();
        return Results.Ok(new ApplicationDetailResponse(ToResponse(application), application.StateHistory.OrderBy(history => history.OccurredAt).Select(ToResponse).ToList()));
    }

    private static async Task<IResult> TransitionAsync(Guid applicationId, TransitionApplicationRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Length > 2000) return Results.BadRequest(new { detail = "Reason is required and has a 2000-character limit." });
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var application = await dbContext.CareerApplications.SingleOrDefaultAsync(item => item.Id == applicationId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId, cancellationToken);
        if (application is null) return Results.NotFound();
        if (!ApplicationWorkflowPolicy.CanTransition(application.Status, request.NewStatus)) return Results.Conflict(new { detail = $"{application.Status} cannot transition to {request.NewStatus}." });

        ApprovalRequest? approval = null;
        if (request.NewStatus == ApplicationStatus.Applied)
        {
            var opportunity = await dbContext.Opportunities.SingleAsync(item => item.Id == application.OpportunityId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId, cancellationToken);
            approval = await dbContext.ApprovalRequests.AsNoTracking().SingleOrDefaultAsync(item => item.ApplicationId == application.Id && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId && item.Type == ApprovalRequestType.SubmitApplication, cancellationToken);
            if (approval is null || approval.Status != ApprovalRequestStatus.Approved || approval.ExpiresAt <= DateTimeOffset.UtcNow || approval.TargetFingerprint != ApplicationWorkflowPolicy.CreateFingerprint(application, opportunity))
            {
                return Results.Conflict(new { detail = "A current approval for this exact application package is required before recording a submission." });
            }
            var executionTime = DateTimeOffset.UtcNow;
            var executed = await dbContext.ApprovalRequests.Where(item => item.Id == approval.Id && item.Status == ApprovalRequestStatus.Approved && item.TargetFingerprint == approval.TargetFingerprint).ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.Status, ApprovalRequestStatus.Executed)
                .SetProperty(item => item.DecidedAt, executionTime), cancellationToken);
            if (executed == 0) return Results.Conflict(new { detail = "The approval was changed before this submission could be recorded." });
            dbContext.ApprovalDecisions.Add(new ApprovalDecision { Id = Guid.NewGuid(), ApprovalRequestId = approval.Id, PreviousStatus = ApprovalRequestStatus.Approved, NewStatus = ApprovalRequestStatus.Executed, ActorUserId = context.UserId, Reason = "Candidate recorded the external application submission.", OccurredAt = executionTime });
            application.AppliedAt = executionTime;
        }

        var previous = application.Status;
        application.Status = request.NewStatus;
        application.UpdatedAt = DateTimeOffset.UtcNow;
        dbContext.ApplicationStateHistories.Add(new ApplicationStateHistory { Id = Guid.NewGuid(), TenantId = context.Workspace!.Id, ApplicationId = application.Id, PreviousStatus = previous, NewStatus = application.Status, Reason = request.Reason.Trim(), Source = ApplicationTransitionSource.User, ActorUserId = context.UserId, ApprovalRequestId = approval?.Id, OccurredAt = application.UpdatedAt });
        dbContext.OutboxMessages.Add(OutboxMessageFactory.Create(
            context.Workspace.Id,
            context.UserId,
            application.Status == ApplicationStatus.Applied ? "kareerops.application.submitted.v1" : "kareerops.application.stage-changed.v1",
            "application-service",
            new { applicationId = application.Id, previousStatus = previous.ToString(), newStatus = application.Status.ToString(), approvalRequestId = approval?.Id },
            correlationId: application.Id,
            occurredAt: application.UpdatedAt));
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(ToResponse(application));
    }

    private static ApplicationResponse ToResponse(CareerApplication application) => new(application.Id, application.OpportunityId, application.ResumeVersionId, application.Status, application.CreatedAt, application.UpdatedAt, application.AppliedAt);
    private static ApplicationStateHistoryResponse ToResponse(ApplicationStateHistory history) => new(history.Id, history.PreviousStatus, history.NewStatus, history.Reason, history.Source, history.ApprovalRequestId, history.OccurredAt);
    private static ApprovalRequestResponse ToResponse(ApprovalRequest request) => new(request.Id, request.ApplicationId, request.Type, request.Status, request.RequestedAt, request.ExpiresAt, request.DecidedAt);
}

public sealed record PrepareApplicationRequest(Guid ResumeVersionId);
public sealed record TransitionApplicationRequest(ApplicationStatus NewStatus, string Reason);
public sealed record ApplicationResponse(Guid Id, Guid OpportunityId, Guid ResumeVersionId, ApplicationStatus Status, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, DateTimeOffset? AppliedAt);
public sealed record ApplicationDetailResponse(ApplicationResponse Application, IReadOnlyCollection<ApplicationStateHistoryResponse> History);
public sealed record ApplicationStateHistoryResponse(Guid Id, ApplicationStatus? PreviousStatus, ApplicationStatus NewStatus, string Reason, ApplicationTransitionSource Source, Guid? ApprovalRequestId, DateTimeOffset OccurredAt);
public sealed record ApprovalRequestResponse(Guid Id, Guid ApplicationId, ApprovalRequestType Type, ApprovalRequestStatus Status, DateTimeOffset RequestedAt, DateTimeOffset ExpiresAt, DateTimeOffset? DecidedAt);
public sealed record PreparedApplicationResponse(ApplicationResponse Application, ApprovalRequestResponse Approval);
