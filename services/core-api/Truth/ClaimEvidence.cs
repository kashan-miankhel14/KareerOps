namespace KareerOps.CoreApi.Truth;

public sealed class ClaimEvidence
{
    public Guid ClaimId { get; init; }

    public Guid EvidenceId { get; init; }

    public Claim Claim { get; init; } = null!;

    public Evidence Evidence { get; init; } = null!;
}
