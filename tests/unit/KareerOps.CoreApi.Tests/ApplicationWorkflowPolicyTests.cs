using KareerOps.CoreApi.Applications;
using KareerOps.CoreApi.Opportunities;

namespace KareerOps.CoreApi.Tests;

public sealed class ApplicationWorkflowPolicyTests
{
    [Theory]
    [InlineData(ApplicationStatus.AwaitingApproval, ApplicationStatus.Applied)]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.Interview)]
    [InlineData(ApplicationStatus.Interview, ApplicationStatus.Offer)]
    [InlineData(ApplicationStatus.Offer, ApplicationStatus.Closed)]
    public void AllowsForwardTransitions(ApplicationStatus from, ApplicationStatus to)
    {
        Assert.True(ApplicationWorkflowPolicy.CanTransition(from, to));
    }

    [Theory]
    [InlineData(ApplicationStatus.AwaitingApproval, ApplicationStatus.Interview)]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.AwaitingApproval)]
    [InlineData(ApplicationStatus.Rejected, ApplicationStatus.Screening)]
    public void RejectsInvalidTransitions(ApplicationStatus from, ApplicationStatus to)
    {
        Assert.False(ApplicationWorkflowPolicy.CanTransition(from, to));
    }

    [Fact]
    public void FingerprintChangesWhenTheOpportunityChanges()
    {
        var application = new CareerApplication { Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), OwnerUserId = Guid.NewGuid(), OpportunityId = Guid.NewGuid(), ResumeVersionId = Guid.NewGuid() };
        var opportunity = new Opportunity { Id = application.OpportunityId, TenantId = application.TenantId, OwnerUserId = application.OwnerUserId, Title = "Cloud Engineer", CompanyName = "Example Company", Description = "Build cloud services", UpdatedAt = DateTimeOffset.UtcNow };

        var original = ApplicationWorkflowPolicy.CreateFingerprint(application, opportunity);
        opportunity.UpdatedAt = opportunity.UpdatedAt.AddMinutes(1);

        Assert.NotEqual(original, ApplicationWorkflowPolicy.CreateFingerprint(application, opportunity));
    }
}
