namespace KareerOps.CoreApi.Matching;

public sealed class FitAssessment
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public Guid OpportunityId { get; init; }

    public FitEligibilityStatus EligibilityStatus { get; init; }

    public FitConfidence Confidence { get; init; }

    public int TechnicalFitScore { get; init; }

    public int OverallFitScore { get; init; }

    public required string ScoringVersion { get; init; }

    public required string InputSnapshotJson { get; init; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; init; } = [];

    public ICollection<FitExplanation> Explanations { get; init; } = new List<FitExplanation>();
}

public sealed class FitExplanation
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid AssessmentId { get; init; }

    public FitExplanationKind Kind { get; init; }

    public required string Title { get; init; }

    public required string Detail { get; init; }

    public Guid? ClaimId { get; init; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public FitAssessment? Assessment { get; init; }
}

public enum FitEligibilityStatus
{
    NeedsReview,
    InsufficientEvidence
}

public enum FitConfidence
{
    Low,
    Medium,
    High
}

public enum FitExplanationKind
{
    Strength,
    Partial,
    Uncertain,
    MissingEvidence
}
