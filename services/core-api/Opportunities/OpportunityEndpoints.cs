using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Opportunities;

public static class OpportunityEndpoints
{
    public static void MapOpportunityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/opportunities").RequireAuthorization();
        group.MapGet("/", ListAsync);
        group.MapPost("/manual", CreateManualAsync);
        group.MapPut("/{opportunityId:guid}", UpdateAsync);
    }

    private static async Task<IResult> ListAsync(HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var opportunities = await dbContext.Opportunities.AsNoTracking()
            .Where(item => item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId)
            .OrderByDescending(item => item.UpdatedAt)
            .Select(item => new OpportunityResponse(item.Id, item.Title, item.CompanyName, item.Location, item.Description, item.SourceUrl, item.SourceType, item.NormalizationStatus, item.UpdatedAt))
            .ToListAsync(cancellationToken);
        return Results.Ok(opportunities);
    }

    private static async Task<IResult> CreateManualAsync(UpsertOpportunityRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var error = Validate(request);
        if (error is not null) return Results.BadRequest(new { detail = error });
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var now = DateTimeOffset.UtcNow;
        var opportunity = new Opportunity
        {
            Id = Guid.NewGuid(), TenantId = context.Workspace!.Id, OwnerUserId = context.UserId,
            Title = request.Title.Trim(), CompanyName = request.CompanyName.Trim(), Location = request.Location?.Trim(),
            Description = request.Description.Trim(), SourceUrl = request.SourceUrl?.Trim(), CreatedAt = now, UpdatedAt = now
        };
        dbContext.Opportunities.Add(opportunity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Created($"/api/v1/opportunities/{opportunity.Id}", ToResponse(opportunity));
    }

    private static async Task<IResult> UpdateAsync(Guid opportunityId, UpsertOpportunityRequest request, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var error = Validate(request);
        if (error is not null) return Results.BadRequest(new { detail = error });
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var opportunity = await dbContext.Opportunities.SingleOrDefaultAsync(
            item => item.Id == opportunityId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId,
            cancellationToken);
        if (opportunity is null) return Results.NotFound();
        opportunity.Title = request.Title.Trim(); opportunity.CompanyName = request.CompanyName.Trim();
        opportunity.Location = request.Location?.Trim(); opportunity.Description = request.Description.Trim();
        opportunity.SourceUrl = request.SourceUrl?.Trim(); opportunity.UpdatedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(ToResponse(opportunity));
    }

    private static string? Validate(UpsertOpportunityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Length > 300) return "Title is required and has a 300-character limit.";
        if (string.IsNullOrWhiteSpace(request.CompanyName) || request.CompanyName.Length > 300) return "CompanyName is required and has a 300-character limit.";
        if (string.IsNullOrWhiteSpace(request.Description) || request.Description.Length > 20000) return "Description is required and has a 20000-character limit.";
        if (request.Location?.Length > 300 || request.SourceUrl?.Length > 2000) return "Location has a 300-character limit and SourceUrl has a 2000-character limit.";
        return null;
    }

    private static OpportunityResponse ToResponse(Opportunity opportunity) => new(opportunity.Id, opportunity.Title, opportunity.CompanyName, opportunity.Location, opportunity.Description, opportunity.SourceUrl, opportunity.SourceType, opportunity.NormalizationStatus, opportunity.UpdatedAt);
}

public sealed record UpsertOpportunityRequest(string Title, string CompanyName, string? Location, string Description, string? SourceUrl);
public sealed record OpportunityResponse(Guid Id, string Title, string CompanyName, string? Location, string Description, string? SourceUrl, OpportunitySourceType SourceType, OpportunityNormalizationStatus NormalizationStatus, DateTimeOffset UpdatedAt);
