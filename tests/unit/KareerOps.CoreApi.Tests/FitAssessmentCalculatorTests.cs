using KareerOps.CoreApi.Matching;
using KareerOps.CoreApi.Opportunities;
using KareerOps.CoreApi.Truth;

namespace KareerOps.CoreApi.Tests;

public sealed class FitAssessmentCalculatorTests
{
    [Fact]
    public void CalculateMatchesOnlyVerifiedSkillTextInTheOpportunity()
    {
        var dockerSkill = CreateSkill("Docker");
        var terraformSkill = CreateSkill("Terraform");
        var opportunity = new Opportunity
        {
            Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), OwnerUserId = Guid.NewGuid(),
            Title = "Platform Engineer", CompanyName = "Example Company", Location = "Remote",
            Description = "Operate Docker workloads and improve delivery reliability."
        };

        var result = new FitAssessmentCalculator().Calculate(opportunity, [dockerSkill, terraformSkill]);

        Assert.Equal(FitEligibilityStatus.NeedsReview, result.EligibilityStatus);
        Assert.Equal(FitConfidence.Medium, result.Confidence);
        Assert.Equal(50, result.TechnicalFitScore);
        Assert.Equal(50, result.OverallFitScore);
        Assert.Contains(result.Explanations, item => item.Kind == FitExplanationKind.Strength && item.ClaimId == dockerSkill.Id);
        Assert.Contains(result.Explanations, item => item.Kind == FitExplanationKind.Uncertain && item.ClaimId == terraformSkill.Id);
        Assert.Contains("deterministic-v1", result.InputSnapshotJson, StringComparison.Ordinal);
    }

    [Fact]
    public void CalculateWithoutVerifiedSkillsShowsMissingEvidence()
    {
        var opportunity = new Opportunity
        {
            Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), OwnerUserId = Guid.NewGuid(),
            Title = "Junior Engineer", CompanyName = "Example Company", Description = "Learn cloud engineering with a team."
        };

        var result = new FitAssessmentCalculator().Calculate(opportunity, []);

        Assert.Equal(FitEligibilityStatus.InsufficientEvidence, result.EligibilityStatus);
        Assert.Equal(FitConfidence.Low, result.Confidence);
        Assert.Equal(0, result.OverallFitScore);
        Assert.Contains(result.Explanations, item => item.Kind == FitExplanationKind.MissingEvidence);
    }

    private static Claim CreateSkill(string value) => new()
    {
        Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), OwnerUserId = Guid.NewGuid(), Type = ClaimType.Skill,
        Subject = value, NormalizedValue = value, Status = ClaimStatus.Verified
    };
}
