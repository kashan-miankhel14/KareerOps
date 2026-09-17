namespace KareerOps.CoreApi.Workflow;

public enum AsyncMessageStatus
{
    Pending,
    Processing,
    Processed,
    Failed,
    DeadLettered
}

public enum NotificationChannel
{
    InApp,
    Email
}

public enum NotificationStatus
{
    Pending,
    Processing,
    Delivered,
    Failed,
    DeadLettered
}

public sealed class OutboxMessage
{
    public Guid Id { get; init; }
    public Guid TenantId { get; init; }
    public Guid OwnerUserId { get; init; }
    public Guid EventId { get; init; }
    public required string EventType { get; init; }
    public int EventVersion { get; init; }
    public DateTimeOffset OccurredAt { get; init; }
    public required string Producer { get; init; }
    public Guid CorrelationId { get; init; }
    public Guid? CausationId { get; init; }
    public required string PayloadJson { get; init; }
    public AsyncMessageStatus Status { get; set; } = AsyncMessageStatus.Pending;
    public DateTimeOffset AvailableAt { get; set; }
    public int AttemptCount { get; set; }
    public DateTimeOffset? LockedAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; }
    public string? LastError { get; set; }
    public byte[] RowVersion { get; init; } = [];
}

public sealed class InboxMessage
{
    public Guid Id { get; init; }
    public Guid TenantId { get; init; }
    public Guid OwnerUserId { get; init; }
    public required string ConsumerName { get; init; }
    public Guid EventId { get; init; }
    public required string EventType { get; init; }
    public DateTimeOffset ReceivedAt { get; init; }
    public AsyncMessageStatus Status { get; set; } = AsyncMessageStatus.Pending;
    public int AttemptCount { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; }
    public string? LastError { get; set; }
    public byte[] RowVersion { get; init; } = [];
}

public sealed class NotificationRequest
{
    public Guid Id { get; init; }
    public Guid TenantId { get; init; }
    public Guid OwnerUserId { get; init; }
    public required string Type { get; init; }
    public NotificationChannel Channel { get; init; } = NotificationChannel.InApp;
    public required string Title { get; init; }
    public required string Body { get; init; }
    public string? RelatedEntityType { get; init; }
    public Guid? RelatedEntityId { get; init; }
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset AvailableAt { get; set; }
    public int AttemptCount { get; set; }
    public DateTimeOffset? DeliveredAt { get; set; }
    public DateTimeOffset? ReadAt { get; set; }
    public string? LastError { get; set; }
    public byte[] RowVersion { get; init; } = [];
}

public static class OutboxMessageFactory
{
    public static OutboxMessage Create(
        Guid tenantId,
        Guid ownerUserId,
        string eventType,
        string producer,
        object payload,
        Guid? correlationId = null,
        Guid? causationId = null,
        DateTimeOffset? occurredAt = null,
        Guid? eventId = null)
    {
        var timestamp = occurredAt ?? DateTimeOffset.UtcNow;
        var envelope = new
        {
            eventId = eventId ?? Guid.NewGuid(),
            eventType,
            eventVersion = 1,
            occurredAt = timestamp,
            producer,
            correlationId = correlationId ?? Guid.NewGuid(),
            causationId,
            tenantId,
            ownerUserId,
            payload
        };

        return new OutboxMessage
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            OwnerUserId = ownerUserId,
            EventId = envelope.eventId,
            EventType = eventType,
            EventVersion = 1,
            OccurredAt = timestamp,
            Producer = producer,
            CorrelationId = envelope.correlationId,
            CausationId = causationId,
            PayloadJson = System.Text.Json.JsonSerializer.Serialize(envelope),
            AvailableAt = timestamp
        };
    }

    public static NotificationRequest CreateNotification(
        Guid tenantId,
        Guid ownerUserId,
        string type,
        string title,
        string body,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null,
        NotificationChannel channel = NotificationChannel.InApp,
        DateTimeOffset? createdAt = null)
    {
        var timestamp = createdAt ?? DateTimeOffset.UtcNow;
        return new NotificationRequest
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            OwnerUserId = ownerUserId,
            Type = type,
            Channel = channel,
            Title = title,
            Body = body,
            RelatedEntityType = relatedEntityType,
            RelatedEntityId = relatedEntityId,
            CreatedAt = timestamp,
            AvailableAt = timestamp
        };
    }
}
