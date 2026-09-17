namespace KareerOps.CoreApi.Truth;

public static class ClaimPolicyService
{
    public static bool HasVerifiedSupportingEvidence(Claim claim)
    {
        return claim.EvidenceLinks.Any(link => link.Evidence.Status == EvidenceStatus.Verified);
    }

    public static bool IsPermittedForGeneratedArtifact(Claim claim)
    {
        return claim.Status == ClaimStatus.Verified
            && HasVerifiedSupportingEvidence(claim);
    }
}
