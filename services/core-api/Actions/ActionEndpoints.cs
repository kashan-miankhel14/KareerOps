using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Actions;

public static class ActionEndpoints
{
    public static void MapActionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/actions").RequireAuthorization();
        group.MapGet("/", ListAsync);
        group.MapPost("/{actionId:guid}/complete", CompleteAsync);
    }

    private static async Task<IResult> ListAsync(HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var actions = await dbContext.ActionItems.AsNoTracking()
            .Where(item => item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId)
            .OrderBy(item => item.Status == ActionItemStatus.Open ? 0 : 1).ThenByDescending(item => item.Priority).ThenByDescending(item => item.CreatedAt)
            .Select(item => new ActionItemResponse(item.Id, item.Type, item.Priority, item.Title, item.Description, item.RelatedEntityType, item.RelatedEntityId, item.DueAt, item.Status, item.Source, item.CreatedAt, item.CompletedAt))
            .ToListAsync(cancellationToken);
        return Results.Ok(actions);
    }

    private static async Task<IResult> CompleteAsync(Guid actionId, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var action = await dbContext.ActionItems.SingleOrDefaultAsync(item => item.Id == actionId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId, cancellationToken);
        if (action is null) return Results.NotFound();
        if (action.Status == ActionItemStatus.Completed) return Results.Ok(ToResponse(action));
        if (action.Status is ActionItemStatus.Dismissed or ActionItemStatus.Expired) return Results.Conflict(new { detail = "A dismissed or expired action cannot be completed." });
        action.Status = ActionItemStatus.Completed;
        action.CompletedAt = DateTimeOffset.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Ok(ToResponse(action));
    }

    private static ActionItemResponse ToResponse(ActionItem item) => new(item.Id, item.Type, item.Priority, item.Title, item.Description, item.RelatedEntityType, item.RelatedEntityId, item.DueAt, item.Status, item.Source, item.CreatedAt, item.CompletedAt);
}

public sealed record ActionItemResponse(Guid Id, ActionItemType Type, ActionItemPriority Priority, string Title, string Description, string RelatedEntityType, Guid RelatedEntityId, DateTimeOffset? DueAt, ActionItemStatus Status, ActionItemSource Source, DateTimeOffset CreatedAt, DateTimeOffset? CompletedAt);
