namespace KareerOps.CoreApi.Truth;

public sealed class ClaimVerification
{
    public Guid Id { get; init; }

    public Guid ClaimId { get; init; }

    public Guid VerifiedByUserId { get; init; }

    public VerificationMethod Method { get; init; }

    public required string Notes { get; init; }

    public DateTimeOffset RecordedAt { get; init; } = DateTimeOffset.UtcNow;

    public Claim Claim { get; init; } = null!;
}

public enum VerificationMethod
{
    CandidateApproval,
    ManualReview,
    SourceValidation
}
