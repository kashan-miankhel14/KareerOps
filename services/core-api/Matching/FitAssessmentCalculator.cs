using System.Text.Json;
using KareerOps.CoreApi.Opportunities;
using KareerOps.CoreApi.Truth;

namespace KareerOps.CoreApi.Matching;

public sealed class FitAssessmentCalculator
{
    public const string ScoringVersion = "deterministic-v1";

    public FitAssessmentDraft Calculate(Opportunity opportunity, IReadOnlyCollection<Claim> verifiedSkillClaims)
    {
        var opportunityText = $"{opportunity.Title} {opportunity.CompanyName} {opportunity.Description}".ToLowerInvariant();
        var matchedClaims = verifiedSkillClaims
            .Where(claim => opportunityText.Contains(claim.NormalizedValue.Trim().ToLowerInvariant(), StringComparison.Ordinal))
            .ToList();
        var unmatchedClaims = verifiedSkillClaims.Except(matchedClaims).ToList();
        var score = verifiedSkillClaims.Count == 0
            ? 0
            : (int)Math.Round(100d * matchedClaims.Count / verifiedSkillClaims.Count, MidpointRounding.AwayFromZero);
        var confidence = verifiedSkillClaims.Count switch
        {
            0 => FitConfidence.Low,
            <= 2 => FitConfidence.Medium,
            _ => FitConfidence.High
        };
        var eligibility = verifiedSkillClaims.Count == 0
            ? FitEligibilityStatus.InsufficientEvidence
            : FitEligibilityStatus.NeedsReview;
        var explanations = new List<FitExplanationDraft>();

        explanations.Add(new(
            eligibility == FitEligibilityStatus.InsufficientEvidence ? FitExplanationKind.MissingEvidence : FitExplanationKind.Uncertain,
            "Eligibility needs review",
            eligibility == FitEligibilityStatus.InsufficientEvidence
                ? "Add and verify skill evidence before relying on this assessment."
                : "A manual opportunity does not yet contain structured eligibility rules, so a person must confirm eligibility.",
            null));

        explanations.AddRange(matchedClaims.Select(claim => new FitExplanationDraft(
            FitExplanationKind.Strength,
            $"Verified skill mentioned: {claim.NormalizedValue}",
            "The opportunity text directly mentions this verified skill claim.",
            claim.Id)));

        explanations.AddRange(unmatchedClaims.Select(claim => new FitExplanationDraft(
            FitExplanationKind.Uncertain,
            $"No direct mention: {claim.NormalizedValue}",
            "The supplied opportunity text does not directly mention this verified skill. It is not treated as a requirement gap.",
            claim.Id)));

        var snapshot = JsonSerializer.Serialize(new FitAssessmentInputSnapshot(
            ScoringVersion,
            opportunity.Id,
            opportunity.UpdatedAt,
            verifiedSkillClaims.Select(claim => new FitAssessmentClaimSnapshot(claim.Id, claim.NormalizedValue)).ToList(),
            matchedClaims.Select(claim => claim.Id).ToList()));

        return new FitAssessmentDraft(eligibility, confidence, score, score, snapshot, explanations);
    }
}

public sealed record FitAssessmentDraft(
    FitEligibilityStatus EligibilityStatus,
    FitConfidence Confidence,
    int TechnicalFitScore,
    int OverallFitScore,
    string InputSnapshotJson,
    IReadOnlyCollection<FitExplanationDraft> Explanations);

public sealed record FitExplanationDraft(FitExplanationKind Kind, string Title, string Detail, Guid? ClaimId);

public sealed record FitAssessmentInputSnapshot(
    string ScoringVersion,
    Guid OpportunityId,
    DateTimeOffset OpportunityUpdatedAt,
    IReadOnlyCollection<FitAssessmentClaimSnapshot> VerifiedSkillClaims,
    IReadOnlyCollection<Guid> MatchedClaimIds);

public sealed record FitAssessmentClaimSnapshot(Guid Id, string NormalizedValue);
