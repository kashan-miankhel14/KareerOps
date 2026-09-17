using KareerOps.CoreApi.Actions;
using KareerOps.CoreApi.Opportunities;
using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using KareerOps.CoreApi.Truth;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Matching;

public static class FitAssessmentEndpoints
{
    public static void MapFitAssessmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/opportunities").RequireAuthorization();
        group.MapPost("/{opportunityId:guid}/match", AssessAsync);
        group.MapGet("/{opportunityId:guid}/assessments", ListAsync);
    }

    private static async Task<IResult> AssessAsync(Guid opportunityId, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, FitAssessmentCalculator calculator, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var opportunity = await dbContext.Opportunities.SingleOrDefaultAsync(item => item.Id == opportunityId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId, cancellationToken);
        if (opportunity is null) return Results.NotFound();

        var verifiedSkills = await dbContext.Claims
            .Include(claim => claim.EvidenceLinks).ThenInclude(link => link.Evidence)
            .Where(claim => claim.TenantId == context.Workspace!.Id && claim.OwnerUserId == context.UserId && claim.Type == ClaimType.Skill && claim.Status == ClaimStatus.Verified && claim.EvidenceLinks.Any(link => link.Evidence.Status == EvidenceStatus.Verified))
            .ToListAsync(cancellationToken);
        var draft = calculator.Calculate(opportunity, verifiedSkills);
        var assessment = new FitAssessment
        {
            Id = Guid.NewGuid(), TenantId = context.Workspace!.Id, OwnerUserId = context.UserId, OpportunityId = opportunity.Id,
            EligibilityStatus = draft.EligibilityStatus, Confidence = draft.Confidence, TechnicalFitScore = draft.TechnicalFitScore,
            OverallFitScore = draft.OverallFitScore, ScoringVersion = FitAssessmentCalculator.ScoringVersion, InputSnapshotJson = draft.InputSnapshotJson
        };
        foreach (var explanation in draft.Explanations)
        {
            assessment.Explanations.Add(new FitExplanation
            {
                Id = Guid.NewGuid(), TenantId = context.Workspace.Id, AssessmentId = assessment.Id, Kind = explanation.Kind,
                Title = explanation.Title, Detail = explanation.Detail, ClaimId = explanation.ClaimId
            });
        }
        dbContext.FitAssessments.Add(assessment);

        var deduplicationKey = $"review-opportunity:{opportunity.Id:N}";
        var existingAction = await dbContext.ActionItems.AnyAsync(item => item.TenantId == context.Workspace.Id && item.OwnerUserId == context.UserId && item.DeduplicationKey == deduplicationKey, cancellationToken);
        if (!existingAction)
        {
            dbContext.ActionItems.Add(new ActionItem
            {
                Id = Guid.NewGuid(), TenantId = context.Workspace.Id, OwnerUserId = context.UserId,
                Type = ActionItemType.ReviewOpportunity, Priority = GetPriority(draft.OverallFitScore),
                Title = $"Review fit: {opportunity.Title} at {opportunity.CompanyName}",
                Description = "Review the explainable fit assessment and confirm whether to shortlist this opportunity.",
                RelatedEntityType = "Opportunity", RelatedEntityId = opportunity.Id, Source = ActionItemSource.FitAssessment,
                DeduplicationKey = deduplicationKey
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return Results.Created($"/api/v1/opportunities/{opportunity.Id}/assessments/{assessment.Id}", ToResponse(assessment));
    }

    private static async Task<IResult> ListAsync(Guid opportunityId, HttpContext httpContext, ActiveWorkspaceResolver workspaceResolver, KareerOpsDbContext dbContext, CancellationToken cancellationToken)
    {
        var context = await workspaceResolver.ResolveAsync(httpContext, cancellationToken);
        if (context.Error is not null) return context.Error;
        var hasOpportunity = await dbContext.Opportunities.AnyAsync(item => item.Id == opportunityId && item.TenantId == context.Workspace!.Id && item.OwnerUserId == context.UserId, cancellationToken);
        if (!hasOpportunity) return Results.NotFound();
        var assessments = await dbContext.FitAssessments.AsNoTracking()
            .Include(assessment => assessment.Explanations)
            .Where(assessment => assessment.OpportunityId == opportunityId && assessment.TenantId == context.Workspace!.Id && assessment.OwnerUserId == context.UserId)
            .OrderByDescending(assessment => assessment.CreatedAt)
            .ToListAsync(cancellationToken);
        return Results.Ok(assessments.Select(ToResponse));
    }

    private static ActionItemPriority GetPriority(int score) => score switch
    {
        >= 67 => ActionItemPriority.High,
        >= 34 => ActionItemPriority.Medium,
        _ => ActionItemPriority.Low
    };

    private static FitAssessmentResponse ToResponse(FitAssessment assessment) => new(
        assessment.Id, assessment.OpportunityId, assessment.EligibilityStatus, assessment.Confidence,
        assessment.TechnicalFitScore, assessment.OverallFitScore, assessment.ScoringVersion, assessment.CreatedAt,
        assessment.Explanations.OrderBy(item => item.CreatedAt).Select(item => new FitExplanationResponse(item.Id, item.Kind, item.Title, item.Detail, item.ClaimId)).ToList());
}

public sealed record FitAssessmentResponse(Guid Id, Guid OpportunityId, FitEligibilityStatus EligibilityStatus, FitConfidence Confidence, int TechnicalFitScore, int OverallFitScore, string ScoringVersion, DateTimeOffset CreatedAt, IReadOnlyCollection<FitExplanationResponse> Explanations);
public sealed record FitExplanationResponse(Guid Id, FitExplanationKind Kind, string Title, string Detail, Guid? ClaimId);
