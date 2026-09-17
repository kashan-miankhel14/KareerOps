namespace KareerOps.CoreApi.Truth;

public sealed class Evidence
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public EvidenceType Type { get; init; }

    public required string Description { get; set; }

    public string? SourceReference { get; set; }

    public EvidenceStatus Status { get; set; } = EvidenceStatus.Proposed;

    public DateTimeOffset CapturedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? ValidFrom { get; set; }

    public DateTimeOffset? ValidTo { get; set; }

    public byte[] RowVersion { get; init; } = [];
}

public enum EvidenceType
{
    CandidateStatement,
    EmploymentRecord,
    ProjectRecord,
    Certification,
    EducationRecord,
    PortfolioArtifact
}

public enum EvidenceStatus
{
    Proposed,
    Verified,
    Rejected,
    Revoked
}
