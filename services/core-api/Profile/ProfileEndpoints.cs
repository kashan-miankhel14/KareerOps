using System.Security.Claims;
using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Profile;

public static class ProfileEndpoints
{
    public static void MapProfileEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/profile").RequireAuthorization();

        group.MapGet("/current", GetCurrentAsync);
        group.MapPut("/current", UpsertCurrentAsync);
    }

    private static async Task<IResult> GetCurrentAsync(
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

        var profile = await dbContext.CandidateProfiles
            .AsNoTracking()
            .Where(profile => profile.TenantId == context.Workspace!.Id && profile.OwnerUserId == context.UserId)
            .Select(profile => new CandidateProfileResponse(profile.Id, profile.DisplayName, profile.Headline, profile.UpdatedAt))
            .SingleOrDefaultAsync(cancellationToken);

        return profile is null ? Results.NotFound() : Results.Ok(profile);
    }

    private static async Task<IResult> UpsertCurrentAsync(
        UpdateCandidateProfileRequest request,
        HttpContext httpContext,
        ActiveWorkspaceResolver workspaceResolver,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName) || request.DisplayName.Length > 200 || request.Headline?.Length > 500)
        {
            return Results.BadRequest(new { detail = "DisplayName is required (maximum 200 characters); Headline has a 500-character limit." });
        }

        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null)
        {
            return context.Error;
        }

        var profile = await dbContext.CandidateProfiles.SingleOrDefaultAsync(
            candidate => candidate.TenantId == context.Workspace!.Id && candidate.OwnerUserId == context.UserId,
            cancellationToken);
        var now = DateTimeOffset.UtcNow;

        if (profile is null)
        {
            profile = new CandidateProfile
            {
                Id = Guid.NewGuid(),
                TenantId = context.Workspace!.Id,
                OwnerUserId = context.UserId,
                DisplayName = request.DisplayName.Trim(),
                Headline = request.Headline?.Trim(),
                CreatedAt = now,
                UpdatedAt = now
            };
            dbContext.CandidateProfiles.Add(profile);
        }
        else
        {
            profile.DisplayName = request.DisplayName.Trim();
            profile.Headline = request.Headline?.Trim();
            profile.UpdatedAt = now;
        }

        var currentVersion = await dbContext.CandidateProfileVersions
            .Where(version => version.ProfileId == profile.Id)
            .Select(version => (int?)version.VersionNumber)
            .MaxAsync(cancellationToken) ?? 0;
        dbContext.CandidateProfileVersions.Add(new CandidateProfileVersion
        {
            Id = Guid.NewGuid(),
            TenantId = profile.TenantId,
            ProfileId = profile.Id,
            VersionNumber = currentVersion + 1,
            DisplayName = profile.DisplayName,
            Headline = profile.Headline,
            CreatedByUserId = context.UserId,
            CreatedAt = now
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(new CandidateProfileResponse(profile.Id, profile.DisplayName, profile.Headline, profile.UpdatedAt));
    }

}

public sealed record UpdateCandidateProfileRequest(string DisplayName, string? Headline);

public sealed record CandidateProfileResponse(Guid Id, string DisplayName, string? Headline, DateTimeOffset UpdatedAt);
