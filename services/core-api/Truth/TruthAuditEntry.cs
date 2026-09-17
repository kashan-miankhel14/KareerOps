namespace KareerOps.CoreApi.Truth;

public sealed class TruthAuditEntry
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid ActorUserId { get; init; }

    public required string EntityType { get; init; }

    public Guid EntityId { get; init; }

    public TruthAuditAction Action { get; init; }

    public required string Reason { get; init; }

    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}

public enum TruthAuditAction
{
    EvidenceVerified,
    EvidenceRevoked,
    ClaimVerified,
    ClaimRevoked
}
