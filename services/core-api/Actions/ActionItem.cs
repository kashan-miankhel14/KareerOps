namespace KareerOps.CoreApi.Actions;

public sealed class ActionItem
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public ActionItemType Type { get; init; }

    public ActionItemPriority Priority { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    public required string RelatedEntityType { get; init; }

    public Guid RelatedEntityId { get; init; }

    public DateTimeOffset? DueAt { get; init; }

    public ActionItemStatus Status { get; set; } = ActionItemStatus.Open;

    public ActionItemSource Source { get; init; }

    public required string DeduplicationKey { get; init; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? CompletedAt { get; set; }

    public byte[] RowVersion { get; init; } = [];
}

public enum ActionItemType
{
    ReviewOpportunity
}

public enum ActionItemPriority
{
    Low,
    Medium,
    High,
    Urgent
}

public enum ActionItemStatus
{
    Open,
    InProgress,
    Completed,
    Dismissed,
    Expired
}

public enum ActionItemSource
{
    FitAssessment
}
