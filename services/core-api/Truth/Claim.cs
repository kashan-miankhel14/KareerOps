namespace KareerOps.CoreApi.Truth;

public sealed class Claim
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public ClaimType Type { get; init; }

    public required string Subject { get; set; }

    public required string NormalizedValue { get; set; }

    public ClaimStatus Status { get; set; } = ClaimStatus.Proposed;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; init; } = [];

    public ICollection<ClaimEvidence> EvidenceLinks { get; init; } = new List<ClaimEvidence>();
}

public enum ClaimType
{
    Skill,
    Employment,
    Education,
    Certification,
    Project,
    ProfessionalSummary
}

public enum ClaimStatus
{
    Proposed,
    Verified,
    Rejected,
    Revoked
}
