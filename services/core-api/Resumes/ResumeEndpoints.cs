using System.Text.Json;
using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Profile;
using KareerOps.CoreApi.Tenants;
using KareerOps.CoreApi.Truth;
using KareerOps.CoreApi.Workflow;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Resumes;

public static class ResumeEndpoints
{
    public static void MapResumeEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/resumes").RequireAuthorization();
        group.MapGet("/variants", ListVariantsAsync);
        group.MapGet("/versions", ListVersionsAsync);
        group.MapPost("/variants", CreateVariantAsync);
        group.MapPost("/variants/{variantId:guid}/generate", GenerateAsync);
        group.MapGet("/versions/{resumeVersionId:guid}/manifest", GetManifestAsync);
    }

    private static async Task<IResult> ListVariantsAsync(HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var variants = await dbContext.ResumeVariants.AsNoTracking()
            .Where(variant => variant.TenantId == context.Workspace!.Id && variant.OwnerUserId == context.UserId)
            .OrderByDescending(variant => variant.UpdatedAt)
            .Select(variant => new ResumeVariantResponse(variant.Id, variant.Name, variant.TargetRole, variant.TemplateId, variant.UpdatedAt))
            .ToListAsync(cancellationToken);
        return Results.Ok(variants);
    }

    private static async Task<IResult> CreateVariantAsync(CreateResumeVariantRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 200 || request.TargetRole?.Length > 300)
        {
            return Results.BadRequest(new { detail = "Name is required (maximum 200 characters); TargetRole has a 300-character limit." });
        }
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var variant = new ResumeVariant
        {
            Id = Guid.NewGuid(), TenantId = context.Workspace!.Id, OwnerUserId = context.UserId,
            Name = request.Name.Trim(), TargetRole = request.TargetRole?.Trim(), TemplateId = ResumeArtifactRenderer.TemplateId
        };
        dbContext.ResumeVariants.Add(variant);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Created($"/api/v1/resumes/variants/{variant.Id}", ToResponse(variant));
    }

    private static async Task<IResult> ListVersionsAsync(HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;

        var versions = await dbContext.ResumeVersions.AsNoTracking()
            .Where(version => version.TenantId == context.Workspace!.Id && version.OwnerUserId == context.UserId)
            .OrderByDescending(version => version.GeneratedAt)
            .Select(version => new ResumeVersionSummaryResponse(version.Id, version.VariantId, version.VersionNumber, version.TemplateId, version.GeneratedAt))
            .ToListAsync(cancellationToken);
        return Results.Ok(versions);
    }

    private static async Task<IResult> GenerateAsync(Guid variantId, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, ResumeArtifactRenderer renderer, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var variant = await dbContext.ResumeVariants.SingleOrDefaultAsync(variant => variant.Id == variantId && variant.TenantId == context.Workspace!.Id && variant.OwnerUserId == context.UserId, cancellationToken);
        if (variant is null) return Results.NotFound();
        var profile = await dbContext.CandidateProfiles.AsNoTracking().SingleOrDefaultAsync(candidate => candidate.TenantId == context.Workspace!.Id && candidate.OwnerUserId == context.UserId, cancellationToken);
        if (profile is null) return Results.Conflict(new { detail = "Create a candidate profile before generating a resume." });
        var profileVersion = await dbContext.CandidateProfileVersions.AsNoTracking()
            .Where(version => version.ProfileId == profile.Id && version.TenantId == context.Workspace!.Id)
            .OrderByDescending(version => version.VersionNumber)
            .FirstOrDefaultAsync(cancellationToken);
        if (profileVersion is null) return Results.Conflict(new { detail = "Create a profile version before generating a resume." });

        var permittedClaims = await dbContext.Claims
            .Include(claim => claim.EvidenceLinks).ThenInclude(link => link.Evidence)
            .Where(claim => claim.TenantId == context.Workspace!.Id && claim.OwnerUserId == context.UserId && claim.Status == ClaimStatus.Verified && claim.EvidenceLinks.Any(link => link.Evidence.Status == EvidenceStatus.Verified))
            .ToListAsync(cancellationToken);
        if (permittedClaims.Count == 0) return Results.Conflict(new { detail = "Verify at least one claim with current verified evidence before generating a resume." });

        var artifact = renderer.Render(profile, variant.TargetRole, permittedClaims);
        var versionNumber = (await dbContext.ResumeVersions.Where(version => version.VariantId == variant.Id).Select(version => (int?)version.VersionNumber).MaxAsync(cancellationToken) ?? 0) + 1;
        var version = new ResumeVersion
        {
            Id = Guid.NewGuid(), TenantId = context.Workspace!.Id, OwnerUserId = context.UserId, VariantId = variant.Id,
            ProfileVersionId = profileVersion.Id, VersionNumber = versionNumber, TemplateId = variant.TemplateId,
            ContentJson = artifact.ContentJson, LatexSource = artifact.LatexSource, AtsPlainText = artifact.AtsPlainText
        };
        foreach (var usage in artifact.ClaimUsages)
        {
            version.ClaimLinks.Add(new ResumeClaimLink
            {
                ResumeVersionId = version.Id, ClaimId = usage.ClaimId, Section = usage.Section,
                RenderedText = usage.RenderedText, EvidenceIdsJson = JsonSerializer.Serialize(usage.EvidenceIds)
            });
        }
        dbContext.ResumeVersions.Add(version);
        var now = version.GeneratedAt;
        var compilationJob = new ResumeCompilationJob
        {
            Id = Guid.NewGuid(),
            TenantId = context.Workspace!.Id,
            OwnerUserId = context.UserId,
            ResumeVersionId = version.Id,
            QueuedAt = now,
            AvailableAt = now
        };
        dbContext.ResumeCompilationJobs.Add(compilationJob);
        dbContext.OutboxMessages.Add(OutboxMessageFactory.Create(
            context.Workspace.Id,
            context.UserId,
            "kareerops.resume.compilation-requested.v1",
            "resume-service",
            new { resumeVersionId = version.Id, compilationJobId = compilationJob.Id, templateId = version.TemplateId },
            correlationId: version.Id,
            occurredAt: now));
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Created($"/api/v1/resumes/versions/{version.Id}/manifest", ToManifest(version));
    }

    private static async Task<IResult> GetManifestAsync(Guid resumeVersionId, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var version = await dbContext.ResumeVersions.AsNoTracking().Include(version => version.ClaimLinks)
            .SingleOrDefaultAsync(version => version.Id == resumeVersionId && version.TenantId == context.Workspace!.Id && version.OwnerUserId == context.UserId, cancellationToken);
        return version is null ? Results.NotFound() : Results.Ok(ToManifest(version));
    }

    private static ResumeVariantResponse ToResponse(ResumeVariant variant) => new(variant.Id, variant.Name, variant.TargetRole, variant.TemplateId, variant.UpdatedAt);

    private static ResumeManifestResponse ToManifest(ResumeVersion version) => new(
        version.Id, version.VariantId, version.VersionNumber, version.ProfileVersionId, version.TemplateId,
        version.ContentJson, version.LatexSource, version.AtsPlainText, version.GeneratedAt,
        version.ClaimLinks.OrderBy(link => link.Section).ThenBy(link => link.ClaimId)
            .Select(link => new ResumeManifestClaimResponse(link.ClaimId, link.Section, link.RenderedText, JsonSerializer.Deserialize<List<Guid>>(link.EvidenceIdsJson) ?? [])).ToList());
}

public sealed record CreateResumeVariantRequest(string Name, string? TargetRole);
public sealed record ResumeVariantResponse(Guid Id, string Name, string? TargetRole, string TemplateId, DateTimeOffset UpdatedAt);
public sealed record ResumeVersionSummaryResponse(Guid Id, Guid VariantId, int VersionNumber, string TemplateId, DateTimeOffset GeneratedAt);
public sealed record ResumeManifestResponse(Guid Id, Guid VariantId, int VersionNumber, Guid ProfileVersionId, string TemplateId, string ContentJson, string LatexSource, string AtsPlainText, DateTimeOffset GeneratedAt, IReadOnlyCollection<ResumeManifestClaimResponse> Claims);
public sealed record ResumeManifestClaimResponse(Guid ClaimId, ResumeSection Section, string RenderedText, IReadOnlyCollection<Guid> EvidenceIds);
