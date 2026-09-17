using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Truth;

public static class EvidenceEndpoints
{
    public static void MapEvidenceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/evidence").RequireAuthorization();

        group.MapGet("/", ListAsync);
        group.MapPost("/", CreateAsync);
        group.MapPost("/{evidenceId:guid}/verify", VerifyAsync);
        group.MapPost("/{evidenceId:guid}/revoke", RevokeAsync);
    }

    private static async Task<IResult> ListAsync(
        HttpContext httpContext,
        ActiveWorkspaceResolver workspaceResolver,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null)
        {
            return context.Error;
        }

        var evidence = await dbContext.EvidenceItems.AsNoTracking()
            .Where(item => item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId)
            .OrderByDescending(item => item.CapturedAt)
            .Select(item => new EvidenceResponse(
                item.Id,
                item.Type,
                item.Description,
                item.SourceReference,
                item.Status,
                item.CapturedAt,
                item.ValidFrom,
                item.ValidTo))
            .ToListAsync(cancellationToken);

        return Results.Ok(evidence);
    }

    private static async Task<IResult> CreateAsync(
        CreateEvidenceRequest request,
        HttpContext httpContext,
        ActiveWorkspaceResolver workspaceResolver,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Description) || request.Description.Length > 4000 || request.SourceReference?.Length > 2000)
        {
            return Results.BadRequest(new { detail = "Description is required (maximum 4000 characters); SourceReference has a 2000-character limit." });
        }

        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null)
        {
            return context.Error;
        }

        var evidence = new Evidence
        {
            Id = Guid.NewGuid(),
            TenantId = context.Workspace!.Id,
            OwnerUserId = context.UserId,
            Type = request.Type,
            Description = request.Description.Trim(),
            SourceReference = request.SourceReference?.Trim(),
            Status = EvidenceStatus.Proposed,
            ValidFrom = request.ValidFrom,
            ValidTo = request.ValidTo
        };
        dbContext.EvidenceItems.Add(evidence);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Results.Created($"/api/v1/evidence/{evidence.Id}", ToResponse(evidence));
    }

    private static Task<IResult> VerifyAsync(Guid evidenceId, ChangeEvidenceStatusRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
        => ChangeStatusAsync(evidenceId, EvidenceStatus.Verified, request, httpContext, workspaceResolver, dbContext, cancellationToken);

    private static Task<IResult> RevokeAsync(Guid evidenceId, ChangeEvidenceStatusRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
        => ChangeStatusAsync(evidenceId, EvidenceStatus.Revoked, request, httpContext, workspaceResolver, dbContext, cancellationToken);

    private static async Task<IResult> ChangeStatusAsync(
        Guid evidenceId,
        EvidenceStatus status,
        ChangeEvidenceStatusRequest request,
        HttpContext httpContext,
        ActiveWorkspaceResolver workspaceResolver,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Length > 2000)
        {
            return Results.BadRequest(new { detail = "Reason is required and has a 2000-character limit." });
        }

        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null)
        {
            return context.Error;
        }

        var evidence = await dbContext.EvidenceItems.SingleOrDefaultAsync(
            item => item.Id == evidenceId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId,
            cancellationToken);
        if (evidence is null)
        {
            return Results.NotFound();
        }

        evidence.Status = status;
        dbContext.TruthAuditEntries.Add(new TruthAuditEntry
        {
            Id = Guid.NewGuid(),
            TenantId = context.Workspace!.Id,
            ActorUserId = context.UserId,
            EntityType = "evidence",
            EntityId = evidence.Id,
            Action = status == EvidenceStatus.Verified ? TruthAuditAction.EvidenceVerified : TruthAuditAction.EvidenceRevoked,
            Reason = request.Reason.Trim()
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(ToResponse(evidence));
    }

    private static EvidenceResponse ToResponse(Evidence evidence) => new(
        evidence.Id,
        evidence.Type,
        evidence.Description,
        evidence.SourceReference,
        evidence.Status,
        evidence.CapturedAt,
        evidence.ValidFrom,
        evidence.ValidTo);

}

public sealed record CreateEvidenceRequest(
    EvidenceType Type,
    string Description,
    string? SourceReference,
    DateTimeOffset? ValidFrom,
    DateTimeOffset? ValidTo);

public sealed record ChangeEvidenceStatusRequest(string Reason);

public sealed record EvidenceResponse(
    Guid Id,
    EvidenceType Type,
    string Description,
    string? SourceReference,
    EvidenceStatus Status,
    DateTimeOffset CapturedAt,
    DateTimeOffset? ValidFrom,
    DateTimeOffset? ValidTo);
