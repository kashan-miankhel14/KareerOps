namespace KareerOps.CoreApi.Applications;

public sealed class CareerApplication
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public Guid OpportunityId { get; init; }

    public Guid ResumeVersionId { get; init; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.AwaitingApproval;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? AppliedAt { get; set; }

    public byte[] RowVersion { get; init; } = [];

    public ICollection<ApplicationStateHistory> StateHistory { get; init; } = new List<ApplicationStateHistory>();
}

public sealed class ApplicationStateHistory
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid ApplicationId { get; init; }

    public ApplicationStatus? PreviousStatus { get; init; }

    public ApplicationStatus NewStatus { get; init; }

    public required string Reason { get; init; }

    public ApplicationTransitionSource Source { get; init; }

    public Guid ActorUserId { get; init; }

    public Guid? ApprovalRequestId { get; init; }

    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;

    public CareerApplication? Application { get; init; }
}

public enum ApplicationStatus
{
    AwaitingApproval,
    Applied,
    Screening,
    Assessment,
    Interview,
    Offer,
    Rejected,
    Withdrawn,
    Closed
}

public enum ApplicationTransitionSource
{
    User,
    EmailAgent,
    SystemRule,
    Import
}
