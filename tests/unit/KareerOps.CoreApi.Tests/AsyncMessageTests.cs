using System.Text.Json;
using KareerOps.CoreApi.Workflow;

namespace KareerOps.CoreApi.Tests;

public sealed class AsyncMessageTests
{
    [Fact]
    public void OutboxFactoryWritesTheRequiredTenantEnvelope()
    {
        var tenantId = Guid.NewGuid();
        var ownerUserId = Guid.NewGuid();
        var message = OutboxMessageFactory.Create(
            tenantId,
            ownerUserId,
            "kareerops.test.created.v1",
            "test-service",
            new { entityId = Guid.NewGuid() });

        using var document = JsonDocument.Parse(message.PayloadJson);
        var root = document.RootElement;
        Assert.Equal(message.EventId, root.GetProperty("eventId").GetGuid());
        Assert.Equal(tenantId, root.GetProperty("tenantId").GetGuid());
        Assert.Equal(ownerUserId, root.GetProperty("ownerUserId").GetGuid());
        Assert.Equal("kareerops.test.created.v1", root.GetProperty("eventType").GetString());
        Assert.Equal(AsyncMessageStatus.Pending, message.Status);
        Assert.Equal(0, message.AttemptCount);
    }

    [Fact]
    public void NotificationFactoryStartsAsAnUnreadInAppRequest()
    {
        var now = DateTimeOffset.UtcNow;
        var notification = OutboxMessageFactory.CreateNotification(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "test.notification",
            "Test notification",
            "Review this item.",
            createdAt: now);

        Assert.Equal(NotificationChannel.InApp, notification.Channel);
        Assert.Equal(NotificationStatus.Pending, notification.Status);
        Assert.Equal(now, notification.CreatedAt);
        Assert.Null(notification.ReadAt);
        Assert.Equal(0, notification.AttemptCount);
    }
}
