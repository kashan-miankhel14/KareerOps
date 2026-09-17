using KareerOps.CoreApi.Truth;

namespace KareerOps.CoreApi.Tests;

public sealed class ClaimPolicyServiceTests
{
    [Fact]
    public void PermitsVerifiedClaimWithVerifiedEvidence()
    {
        var claim = new Claim { Subject = "Terraform", NormalizedValue = "terraform", Status = ClaimStatus.Verified };
        claim.EvidenceLinks.Add(new ClaimEvidence
        {
            ClaimId = claim.Id,
            EvidenceId = Guid.NewGuid(),
            Evidence = new Evidence { Description = "Kashan project record", Status = EvidenceStatus.Verified }
        });

        Assert.True(ClaimPolicyService.IsPermittedForGeneratedArtifact(claim));
    }

    [Fact]
    public void RejectsVerifiedClaimWhenSupportingEvidenceIsRevoked()
    {
        var claim = new Claim { Subject = "Terraform", NormalizedValue = "terraform", Status = ClaimStatus.Verified };
        claim.EvidenceLinks.Add(new ClaimEvidence
        {
            ClaimId = claim.Id,
            EvidenceId = Guid.NewGuid(),
            Evidence = new Evidence { Description = "Revoked project record", Status = EvidenceStatus.Revoked }
        });

        Assert.False(ClaimPolicyService.IsPermittedForGeneratedArtifact(claim));
    }

    [Fact]
    public void RecognizesVerifiedEvidenceAsSufficientToVerifyAProposedClaim()
    {
        var claim = new Claim { Subject = "Terraform", NormalizedValue = "terraform", Status = ClaimStatus.Proposed };
        claim.EvidenceLinks.Add(new ClaimEvidence
        {
            ClaimId = claim.Id,
            EvidenceId = Guid.NewGuid(),
            Evidence = new Evidence { Description = "Kashan project record", Status = EvidenceStatus.Verified }
        });

        Assert.True(ClaimPolicyService.HasVerifiedSupportingEvidence(claim));
        Assert.False(ClaimPolicyService.IsPermittedForGeneratedArtifact(claim));
    }
}
