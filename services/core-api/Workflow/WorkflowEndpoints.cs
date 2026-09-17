using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Workflow;

public static class WorkflowEndpoints
{
    public static void MapWorkflowEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/notifications").RequireAuthorization();
        group.MapGet("/", ListAsync);
        group.MapGet("/unread-count", UnreadCountAsync);
        group.MapPost("/{notificationId:guid}/read", MarkReadAsync);
    }

    private static async Task<IResult> ListAsync(
        bool? unreadOnly,
        HttpContext httpContext,
        ActiveWorkspaceResolver workspaceResolver,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;

        var query = dbContext.NotificationRequests.AsNoTracking()
            .Where(notification => notification.TenantId == context.Workspace!.Id && notification.OwnerUserId == context.UserId);
        if (unreadOnly == true) query = query.Where(notification => notification.ReadAt == null);

        var notificationRows = await query
            .OrderByDescending(notification => notification.CreatedAt)
            .Take(100)
            .Select(notification => new
            {
                notification.Id,
                notification.Type,
                notification.Channel,
                notification.Title,
                notification.Body,
                notification.RelatedEntityType,
                notification.RelatedEntityId,
                notification.Status,
                notification.CreatedAt,
                notification.DeliveredAt,
                notification.ReadAt
            })
            .ToListAsync(cancellationToken);
        var notifications = notificationRows.Select(notification => new NotificationResponse(
            notification.Id,
            notification.Type,
            notification.Channel,
            notification.Title,
            notification.Body,
            notification.RelatedEntityType,
            notification.RelatedEntityId,
            notification.Status,
            notification.CreatedAt,
            notification.DeliveredAt,
            notification.ReadAt)).ToList();
        return Results.Ok(notifications);
    }

    private static async Task<IResult> UnreadCountAsync(
        HttpContext httpContext,
        ActiveWorkspaceResolver workspaceResolver,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;

        var count = await dbContext.NotificationRequests.AsNoTracking()
            .CountAsync(notification => notification.TenantId == context.Workspace!.Id && notification.OwnerUserId == context.UserId && notification.ReadAt == null, cancellationToken);
        return Results.Ok(new NotificationUnreadCountResponse(count));
    }

    private static async Task<IResult> MarkReadAsync(
        Guid notificationId,
        HttpContext httpContext,
        ActiveWorkspaceResolver workspaceResolver,
        KareerOpsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;

        var now = DateTimeOffset.UtcNow;
        var changed = await dbContext.NotificationRequests
            .Where(notification => notification.Id == notificationId && notification.TenantId == context.Workspace!.Id && notification.OwnerUserId == context.UserId && notification.ReadAt == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(notification => notification.ReadAt, now), cancellationToken);
        if (changed == 0)
        {
            var notificationExists = await dbContext.NotificationRequests.AsNoTracking()
                .AnyAsync(notification => notification.Id == notificationId && notification.TenantId == context.Workspace!.Id && notification.OwnerUserId == context.UserId, cancellationToken);
            return notificationExists ? Results.Ok() : Results.NotFound();
        }

        return Results.Ok();
    }

    private static NotificationResponse ToResponse(NotificationRequest notification) => new(
        notification.Id,
        notification.Type,
        notification.Channel,
        notification.Title,
        notification.Body,
        notification.RelatedEntityType,
        notification.RelatedEntityId,
        notification.Status,
        notification.CreatedAt,
        notification.DeliveredAt,
        notification.ReadAt);
}

public sealed record NotificationResponse(
    Guid Id,
    string Type,
    NotificationChannel Channel,
    string Title,
    string Body,
    string? RelatedEntityType,
    Guid? RelatedEntityId,
    NotificationStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? DeliveredAt,
    DateTimeOffset? ReadAt);

public sealed record NotificationUnreadCountResponse(int Count);
