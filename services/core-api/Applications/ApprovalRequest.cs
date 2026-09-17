namespace KareerOps.CoreApi.Applications;

public sealed class ApprovalRequest
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public Guid ApplicationId { get; init; }

    public ApprovalRequestType Type { get; init; }

    public ApprovalRequestStatus Status { get; set; } = ApprovalRequestStatus.Pending;

    public required string TargetFingerprint { get; init; }

    public DateTimeOffset RequestedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset ExpiresAt { get; init; }

    public DateTimeOffset? DecidedAt { get; set; }

    public byte[] RowVersion { get; init; } = [];

    public ICollection<ApprovalDecision> Decisions { get; init; } = new List<ApprovalDecision>();
}

public sealed class ApprovalDecision
{
    public Guid Id { get; init; }

    public Guid ApprovalRequestId { get; init; }

    public ApprovalRequestStatus PreviousStatus { get; init; }

    public ApprovalRequestStatus NewStatus { get; init; }

    public Guid ActorUserId { get; init; }

    public required string Reason { get; init; }

    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;

    public ApprovalRequest? ApprovalRequest { get; init; }
}

public enum ApprovalRequestType
{
    SubmitApplication
}

public enum ApprovalRequestStatus
{
    Pending,
    Approved,
    Rejected,
    Expired,
    Cancelled,
    Executed
}
