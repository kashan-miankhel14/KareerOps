using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Truth;

public static class ClaimEndpoints
{
    public static void MapClaimEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/claims").RequireAuthorization();

        group.MapGet("/", ListAsync);
        group.MapPost("/", CreateAsync);
        group.MapPost("/{claimId:guid}/verify", VerifyAsync);
        group.MapPost("/{claimId:guid}/revoke", RevokeAsync);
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

        var claims = await dbContext.Claims.AsNoTracking()
            .Where(claim => claim.TenantId == context.Workspace!.Id && claim.OwnerUserId == context.UserId)
            .OrderByDescending(claim => claim.UpdatedAt)
            .Select(claim => new ClaimResponse(
                claim.Id,
                claim.Type,
                claim.Subject,
                claim.NormalizedValue,
                claim.Status,
                claim.EvidenceLinks.Select(link => link.EvidenceId).ToList(),
                claim.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Results.Ok(claims);
    }

    private static async Task<IResult> CreateAsync(
        CreateClaimRequest request,
        HttpContext httpContext,
        ActiveWorkspaceResolver workspaceResolver,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Subject) || request.Subject.Length > 300 ||
            string.IsNullOrWhiteSpace(request.NormalizedValue) || request.NormalizedValue.Length > 2000)
        {
            return Results.BadRequest(new { detail = "Subject is required (maximum 300 characters); NormalizedValue is required (maximum 2000 characters)." });
        }

        var evidenceIds = request.EvidenceIds.Distinct().ToArray();
        if (evidenceIds.Length == 0)
        {
            return Results.BadRequest(new { detail = "At least one supporting evidence identifier is required." });
        }

        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null)
        {
            return context.Error;
        }

        var ownedEvidenceCount = await dbContext.EvidenceItems.CountAsync(
            evidence => evidence.TenantId == context.Workspace!.Id &&
                        evidence.OwnerUserId == context.UserId &&
                        evidenceIds.Contains(evidence.Id),
            cancellationToken);
        if (ownedEvidenceCount != evidenceIds.Length)
        {
            return Results.BadRequest(new { detail = "Every linked evidence record must belong to the active workspace and authenticated owner." });
        }

        var claimId = Guid.NewGuid();
        var claim = new Claim
        {
            Id = claimId,
            TenantId = context.Workspace!.Id,
            OwnerUserId = context.UserId,
            Type = request.Type,
            Subject = request.Subject.Trim(),
            NormalizedValue = request.NormalizedValue.Trim(),
            Status = ClaimStatus.Proposed,
            EvidenceLinks = evidenceIds.Select(evidenceId => new ClaimEvidence { ClaimId = claimId, EvidenceId = evidenceId }).ToList()
        };

        dbContext.Claims.Add(claim);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Created($"/api/v1/claims/{claim.Id}", ToResponse(claim));
    }

    private static async Task<IResult> VerifyAsync(
        Guid claimId,
        ChangeClaimStatusRequest request,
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

        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Length > 2000)
        {
            return Results.BadRequest(new { detail = "Reason is required and has a 2000-character limit." });
        }

        var claim = await FindOwnedClaimAsync(claimId, context, dbContext, cancellationToken);
        if (claim is null)
        {
            return Results.NotFound();
        }

        if (!ClaimPolicyService.HasVerifiedSupportingEvidence(claim))
        {
            return Results.Conflict(new { detail = "A claim requires at least one verified evidence record before it can be verified." });
        }

        claim.Status = ClaimStatus.Verified;
        claim.UpdatedAt = DateTimeOffset.UtcNow;
        dbContext.ClaimVerifications.Add(new ClaimVerification
        {
            Id = Guid.NewGuid(),
            ClaimId = claim.Id,
            VerifiedByUserId = context.UserId,
            Method = VerificationMethod.CandidateApproval,
            Notes = request.Reason.Trim()
        });
        AddAuditEntry(dbContext, context, "claim", claim.Id, TruthAuditAction.ClaimVerified, request.Reason);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(ToResponse(claim));
    }

    private static async Task<IResult> RevokeAsync(
        Guid claimId,
        ChangeClaimStatusRequest request,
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

        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Length > 2000)
        {
            return Results.BadRequest(new { detail = "Reason is required and has a 2000-character limit." });
        }

        var claim = await FindOwnedClaimAsync(claimId, context, dbContext, cancellationToken);
        if (claim is null)
        {
            return Results.NotFound();
        }

        claim.Status = ClaimStatus.Revoked;
        claim.UpdatedAt = DateTimeOffset.UtcNow;
        AddAuditEntry(dbContext, context, "claim", claim.Id, TruthAuditAction.ClaimRevoked, request.Reason);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(ToResponse(claim));
    }

    private static Task<Claim?> FindOwnedClaimAsync(Guid claimId, ActiveWorkspaceContext context, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        return dbContext.Claims.Include(claim => claim.EvidenceLinks).ThenInclude(link => link.Evidence)
            .SingleOrDefaultAsync(
                claim => claim.Id == claimId && claim.TenantId == context.Workspace!.Id && claim.OwnerUserId == context.UserId,
                cancellationToken);
    }

    private static void AddAuditEntry(KareerOpsDbContext dbContext, ActiveWorkspaceContext context, string entityType, Guid entityId, TruthAuditAction action, string reason)
    {
        dbContext.TruthAuditEntries.Add(new TruthAuditEntry
        {
            Id = Guid.NewGuid(),
            TenantId = context.Workspace!.Id,
            ActorUserId = context.UserId,
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            Reason = reason.Trim()
        });
    }

    private static ClaimResponse ToResponse(Claim claim) => new(
        claim.Id,
        claim.Type,
        claim.Subject,
        claim.NormalizedValue,
        claim.Status,
        claim.EvidenceLinks.Select(link => link.EvidenceId).ToList(),
        claim.UpdatedAt);
}

public sealed record CreateClaimRequest(ClaimType Type, string Subject, string NormalizedValue, IReadOnlyCollection<Guid> EvidenceIds);

public sealed record ChangeClaimStatusRequest(string Reason);

public sealed record ClaimResponse(Guid Id, ClaimType Type, string Subject, string NormalizedValue, ClaimStatus Status, IReadOnlyCollection<Guid> EvidenceIds, DateTimeOffset UpdatedAt);
