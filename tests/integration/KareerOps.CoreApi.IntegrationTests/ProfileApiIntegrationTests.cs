using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using KareerOps.CoreApi;
using KareerOps.CoreApi.Actions;
using KareerOps.CoreApi.Applications;
using KareerOps.CoreApi.Matching;
using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Opportunities;
using KareerOps.CoreApi.Resumes;
using KareerOps.CoreApi.Tenants;
using KareerOps.CoreApi.Truth;
using KareerOps.CoreApi.Workflow;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Testcontainers.MsSql;

namespace KareerOps.CoreApi.IntegrationTests;

[Trait("Category", "Integration")]
#pragma warning disable CA1001 // xUnit disposes IAsyncLifetime instances after each test class.
public sealed class ProfileApiIntegrationTests : IAsyncLifetime
{
    private readonly MsSqlContainer database = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest")
        .Build();
    private KareerOpsApiFactory apiFactory = null!;

    public async Task InitializeAsync()
    {
        await database.StartAsync();
        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();
        Environment.SetEnvironmentVariable("ConnectionStrings__KareerOps", database.GetConnectionString());
        apiFactory = new KareerOpsApiFactory(database.GetConnectionString());
    }

    public async Task DisposeAsync()
    {
        await apiFactory.DisposeAsync();
        Environment.SetEnvironmentVariable("ConnectionStrings__KareerOps", null);
        await database.DisposeAsync();
    }

    [Fact]
    public async Task AuthenticatedProfileWriteIsTenantScoped()
    {
        var kashanUserId = Guid.NewGuid();
        var kashanWorkspaceId = Guid.NewGuid();
        var otherWorkspaceId = Guid.NewGuid();

        await using (var dbContext = CreateDbContext())
        {
            dbContext.TenantWorkspaces.AddRange(
                new TenantWorkspace { Id = kashanWorkspaceId, Name = "Kashan Career Workspace" },
                new TenantWorkspace { Id = otherWorkspaceId, Name = "Other Career Workspace" });
            dbContext.WorkspaceMemberships.AddRange(
                new WorkspaceMembership { Id = Guid.NewGuid(), TenantId = kashanWorkspaceId, UserId = kashanUserId },
                new WorkspaceMembership
                {
                    Id = Guid.NewGuid(),
                    TenantId = otherWorkspaceId,
                    UserId = kashanUserId,
                    Status = MembershipStatus.Revoked
                });
            await dbContext.SaveChangesAsync();
        }

        using var client = apiFactory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthenticationHandler.UserIdHeader, kashanUserId.ToString());

        var serviceInfo = await client.GetFromJsonAsync<ServiceInfo>("/");
        Assert.NotNull(serviceInfo);
        Assert.Equal("phase-7-complete", serviceInfo.Phase);

        var updateResponse = await client.PutAsJsonAsync(
            "/api/v1/profile/current",
            new { displayName = "Kashan Saeed", headline = "Career operations builder" });
        var crossWorkspaceResponse = await client.GetAsync("/api/v1/profile/current", CancellationToken.None);

        var updateBody = await updateResponse.Content.ReadAsStringAsync();
        Assert.True(updateResponse.IsSuccessStatusCode, updateBody);

        var evidenceResponse = await client.PostAsJsonAsync("/api/v1/evidence", new
        {
            type = EvidenceType.ProjectRecord,
            description = "Kashan implemented tenant-scoped APIs for a career operations project.",
            sourceReference = "local-demo-project",
            validFrom = (DateTimeOffset?)null,
            validTo = (DateTimeOffset?)null
        });
        evidenceResponse.EnsureSuccessStatusCode();
        var evidence = await evidenceResponse.Content.ReadFromJsonAsync<EvidenceResponse>();
        Assert.NotNull(evidence);

        var verifyEvidenceResponse = await client.PostAsJsonAsync(
            $"/api/v1/evidence/{evidence.Id}/verify",
            new { reason = "Candidate reviewed the project record." });
        verifyEvidenceResponse.EnsureSuccessStatusCode();

        var claimResponse = await client.PostAsJsonAsync("/api/v1/claims", new
        {
            type = ClaimType.Project,
            subject = "Tenant-scoped API implementation",
            normalizedValue = "tenant-scoped-api-implementation",
            evidenceIds = new[] { evidence.Id }
        });
        claimResponse.EnsureSuccessStatusCode();
        var claim = await claimResponse.Content.ReadFromJsonAsync<ClaimResponse>();
        Assert.NotNull(claim);

        var verifyClaimResponse = await client.PostAsJsonAsync(
            $"/api/v1/claims/{claim.Id}/verify",
            new { reason = "Verified evidence supports this project claim." });
        verifyClaimResponse.EnsureSuccessStatusCode();

        var revokeEvidenceResponse = await client.PostAsJsonAsync(
            $"/api/v1/evidence/{evidence.Id}/revoke",
            new { reason = "Candidate revoked this source for a policy test." });
        revokeEvidenceResponse.EnsureSuccessStatusCode();

        var skillEvidenceResponse = await client.PostAsJsonAsync("/api/v1/evidence", new
        {
            type = EvidenceType.ProjectRecord,
            description = "Kashan ran Docker-based local development services for the project.",
            sourceReference = "local-demo-docker-setup",
            validFrom = (DateTimeOffset?)null,
            validTo = (DateTimeOffset?)null
        });
        skillEvidenceResponse.EnsureSuccessStatusCode();
        var skillEvidence = await skillEvidenceResponse.Content.ReadFromJsonAsync<EvidenceResponse>();
        Assert.NotNull(skillEvidence);
        (await client.PostAsJsonAsync($"/api/v1/evidence/{skillEvidence.Id}/verify", new { reason = "Candidate reviewed the Docker project record." })).EnsureSuccessStatusCode();

        var skillClaimResponse = await client.PostAsJsonAsync("/api/v1/claims", new
        {
            type = ClaimType.Skill,
            subject = "Docker",
            normalizedValue = "Docker",
            evidenceIds = new[] { skillEvidence.Id }
        });
        skillClaimResponse.EnsureSuccessStatusCode();
        var skillClaim = await skillClaimResponse.Content.ReadFromJsonAsync<ClaimResponse>();
        Assert.NotNull(skillClaim);
        (await client.PostAsJsonAsync($"/api/v1/claims/{skillClaim.Id}/verify", new { reason = "Verified project evidence supports the Docker skill." })).EnsureSuccessStatusCode();

        var resumeVariantResponse = await client.PostAsJsonAsync("/api/v1/resumes/variants", new { name = "Cloud engineering", targetRole = "Cloud Engineer" });
        resumeVariantResponse.EnsureSuccessStatusCode();
        var resumeVariant = await resumeVariantResponse.Content.ReadFromJsonAsync<ResumeVariantResponse>();
        Assert.NotNull(resumeVariant);
        Assert.Equal("jakes-ats-v1", resumeVariant.TemplateId);

        var resumeGenerationResponse = await client.PostAsync($"/api/v1/resumes/variants/{resumeVariant.Id}/generate", null);
        resumeGenerationResponse.EnsureSuccessStatusCode();
        var resumeManifest = await resumeGenerationResponse.Content.ReadFromJsonAsync<ResumeManifestResponse>();
        Assert.NotNull(resumeManifest);
        Assert.Contains("\\pdfgentounicode=1", resumeManifest.LatexSource, StringComparison.Ordinal);
        Assert.Contains("Docker", resumeManifest.AtsPlainText, StringComparison.Ordinal);
        Assert.DoesNotContain("tenant-scoped-api-implementation", resumeManifest.AtsPlainText, StringComparison.Ordinal);
        var renderedSkill = Assert.Single(resumeManifest.Claims.Where(renderedClaim => renderedClaim.ClaimId == skillClaim.Id));
        Assert.Contains(skillEvidence.Id, renderedSkill.EvidenceIds);

        var resumeManifestResponse = await client.GetAsync($"/api/v1/resumes/versions/{resumeManifest.Id}/manifest", CancellationToken.None);
        resumeManifestResponse.EnsureSuccessStatusCode();

        var opportunityCreateResponse = await client.PostAsJsonAsync("/api/v1/opportunities/manual", new
        {
            title = "Junior Cloud Engineer",
            companyName = "Example Company",
            location = "Remote",
            description = "Build and operate Docker-based cloud services with a collaborative engineering team.",
            sourceUrl = "https://example.invalid/jobs/junior-cloud-engineer"
        });
        opportunityCreateResponse.EnsureSuccessStatusCode();
        var opportunity = await opportunityCreateResponse.Content.ReadFromJsonAsync<OpportunityResponse>();
        Assert.NotNull(opportunity);

        var opportunityUpdateResponse = await client.PutAsJsonAsync(
            $"/api/v1/opportunities/{opportunity.Id}",
            new
            {
                title = "Cloud Engineer",
                companyName = "Example Company",
                location = "Remote - Pakistan",
                description = "Build and operate Docker-based cloud services with a collaborative engineering team.",
                sourceUrl = "https://example.invalid/jobs/cloud-engineer"
            });
        opportunityUpdateResponse.EnsureSuccessStatusCode();

        var opportunityListResponse = await client.GetAsync("/api/v1/opportunities", CancellationToken.None);
        opportunityListResponse.EnsureSuccessStatusCode();
        var opportunities = await opportunityListResponse.Content.ReadFromJsonAsync<List<OpportunityResponse>>();
        Assert.Contains(opportunities!, item => item.Id == opportunity.Id && item.Title == "Cloud Engineer");

        var firstAssessmentResponse = await client.PostAsync($"/api/v1/opportunities/{opportunity.Id}/match", null);
        firstAssessmentResponse.EnsureSuccessStatusCode();
        var firstAssessment = await firstAssessmentResponse.Content.ReadFromJsonAsync<FitAssessmentResponse>();
        Assert.NotNull(firstAssessment);
        Assert.Equal(100, firstAssessment.OverallFitScore);
        Assert.Equal(FitEligibilityStatus.NeedsReview, firstAssessment.EligibilityStatus);
        Assert.Contains(firstAssessment.Explanations, explanation => explanation.Kind == FitExplanationKind.Strength && explanation.ClaimId == skillClaim.Id);

        var secondAssessmentResponse = await client.PostAsync($"/api/v1/opportunities/{opportunity.Id}/match", null);
        secondAssessmentResponse.EnsureSuccessStatusCode();
        var assessmentListResponse = await client.GetAsync($"/api/v1/opportunities/{opportunity.Id}/assessments", CancellationToken.None);
        assessmentListResponse.EnsureSuccessStatusCode();
        var assessments = await assessmentListResponse.Content.ReadFromJsonAsync<List<FitAssessmentResponse>>();
        Assert.Equal(2, assessments!.Count);

        var actionListResponse = await client.GetAsync("/api/v1/actions", CancellationToken.None);
        actionListResponse.EnsureSuccessStatusCode();
        var actions = await actionListResponse.Content.ReadFromJsonAsync<List<ActionItemResponse>>();
        var reviewAction = Assert.Single(actions!.Where(action => action.RelatedEntityId == opportunity.Id));
        Assert.Equal(ActionItemStatus.Open, reviewAction.Status);
        (await client.PostAsync($"/api/v1/actions/{reviewAction.Id}/complete", null)).EnsureSuccessStatusCode();

        var prepareApplicationResponse = await client.PostAsJsonAsync($"/api/v1/opportunities/{opportunity.Id}/prepare-application", new { resumeVersionId = resumeManifest.Id });
        prepareApplicationResponse.EnsureSuccessStatusCode();
        var preparedApplication = await prepareApplicationResponse.Content.ReadFromJsonAsync<PreparedApplicationResponse>();
        Assert.NotNull(preparedApplication);
        Assert.Equal(ApplicationStatus.AwaitingApproval, preparedApplication.Application.Status);
        Assert.Equal(ApprovalRequestStatus.Pending, preparedApplication.Approval.Status);

        var notificationListResponse = await client.GetAsync("/api/v1/notifications?unreadOnly=true", CancellationToken.None);
        notificationListResponse.EnsureSuccessStatusCode();
        var notifications = await notificationListResponse.Content.ReadFromJsonAsync<List<NotificationResponse>>();
        var approvalNotification = Assert.Single(notifications!.Where(notification => notification.RelatedEntityId == preparedApplication.Application.Id));
        Assert.Equal(NotificationStatus.Pending, approvalNotification.Status);
        (await client.PostAsync($"/api/v1/notifications/{approvalNotification.Id}/read", null)).EnsureSuccessStatusCode();

        var unapprovedTransitionResponse = await client.PostAsJsonAsync($"/api/v1/applications/{preparedApplication.Application.Id}/transition", new { newStatus = ApplicationStatus.Applied, reason = "Candidate submitted externally." });
        Assert.Equal(HttpStatusCode.Conflict, unapprovedTransitionResponse.StatusCode);
        var approveResponse = await client.PostAsJsonAsync($"/api/v1/approvals/{preparedApplication.Approval.Id}/approve", new { reason = "Candidate approved this exact resume package." });
        var approveBody = await approveResponse.Content.ReadAsStringAsync();
        Assert.True(approveResponse.IsSuccessStatusCode, approveBody);
        var appliedTransitionResponse = await client.PostAsJsonAsync($"/api/v1/applications/{preparedApplication.Application.Id}/transition", new { newStatus = ApplicationStatus.Applied, reason = "Candidate submitted externally." });
        appliedTransitionResponse.EnsureSuccessStatusCode();
        var application = await appliedTransitionResponse.Content.ReadFromJsonAsync<ApplicationResponse>();
        Assert.NotNull(application);
        Assert.Equal(ApplicationStatus.Applied, application.Status);
        var applicationDetailResponse = await client.GetAsync($"/api/v1/applications/{application.Id}", CancellationToken.None);
        applicationDetailResponse.EnsureSuccessStatusCode();
        var applicationDetail = await applicationDetailResponse.Content.ReadFromJsonAsync<ApplicationDetailResponse>();
        Assert.Equal(2, applicationDetail!.History.Count);
        var duplicateApplicationResponse = await client.PostAsJsonAsync($"/api/v1/opportunities/{opportunity.Id}/prepare-application", new { resumeVersionId = resumeManifest.Id });
        Assert.Equal(HttpStatusCode.Conflict, duplicateApplicationResponse.StatusCode);

        using var crossWorkspaceRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/profile/current");
        crossWorkspaceRequest.Headers.Add(WorkspaceSelection.HeaderName, otherWorkspaceId.ToString());
        var forbiddenResponse = await client.SendAsync(crossWorkspaceRequest);

        using var crossWorkspaceOpportunityRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/opportunities/{opportunity.Id}")
        {
            Content = JsonContent.Create(new
            {
                title = "Unauthorized update",
                companyName = "Example Company",
                location = "Remote",
                description = "This request must never update the opportunity.",
                sourceUrl = "https://example.invalid/jobs/cloud-engineer"
            })
        };
        crossWorkspaceOpportunityRequest.Headers.Add(WorkspaceSelection.HeaderName, otherWorkspaceId.ToString());
        var forbiddenOpportunityResponse = await client.SendAsync(crossWorkspaceOpportunityRequest);

        using var crossWorkspaceAssessmentRequest = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/opportunities/{opportunity.Id}/match");
        crossWorkspaceAssessmentRequest.Headers.Add(WorkspaceSelection.HeaderName, otherWorkspaceId.ToString());
        var forbiddenAssessmentResponse = await client.SendAsync(crossWorkspaceAssessmentRequest);

        using var crossWorkspaceResumeRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/resumes/versions/{resumeManifest.Id}/manifest");
        crossWorkspaceResumeRequest.Headers.Add(WorkspaceSelection.HeaderName, otherWorkspaceId.ToString());
        var forbiddenResumeResponse = await client.SendAsync(crossWorkspaceResumeRequest);

        using var crossWorkspaceApplicationRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/applications/{application.Id}");
        crossWorkspaceApplicationRequest.Headers.Add(WorkspaceSelection.HeaderName, otherWorkspaceId.ToString());
        var forbiddenApplicationResponse = await client.SendAsync(crossWorkspaceApplicationRequest);

        Assert.Equal(HttpStatusCode.OK, crossWorkspaceResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenOpportunityResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenAssessmentResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenResumeResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenApplicationResponse.StatusCode);

        using var crossWorkspaceNotificationRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/notifications");
        crossWorkspaceNotificationRequest.Headers.Add(WorkspaceSelection.HeaderName, otherWorkspaceId.ToString());
        var forbiddenNotificationResponse = await client.SendAsync(crossWorkspaceNotificationRequest);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenNotificationResponse.StatusCode);

        await using var assertionContext = CreateDbContext();
        var auditActions = await assertionContext.TruthAuditEntries.AsNoTracking()
            .Where(entry => entry.TenantId == kashanWorkspaceId)
            .Select(entry => entry.Action)
            .ToListAsync();
        Assert.Contains(TruthAuditAction.EvidenceVerified, auditActions);
        Assert.Contains(TruthAuditAction.ClaimVerified, auditActions);
        Assert.Contains(TruthAuditAction.EvidenceRevoked, auditActions);

        var outboxMessages = await assertionContext.OutboxMessages.AsNoTracking()
            .Where(message => message.TenantId == kashanWorkspaceId)
            .ToListAsync();
        Assert.Contains(outboxMessages, message => message.EventType == "kareerops.resume.compilation-requested.v1");
        Assert.Contains(outboxMessages, message => message.EventType == "kareerops.application.approval-requested.v1");
        Assert.Contains(outboxMessages, message => message.EventType == "kareerops.approval.approved.v1");
        Assert.Contains(outboxMessages, message => message.EventType == "kareerops.application.submitted.v1");
        Assert.All(outboxMessages, message => Assert.Contains(kashanWorkspaceId.ToString(), message.PayloadJson, StringComparison.OrdinalIgnoreCase));

        var compilationJob = Assert.Single(await assertionContext.ResumeCompilationJobs.AsNoTracking().Where(job => job.ResumeVersionId == resumeManifest.Id).ToListAsync());
        Assert.Equal(ResumeCompilationStatus.Queued, compilationJob.Status);
    }

    private KareerOpsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<KareerOpsDbContext>()
            .UseSqlServer(database.GetConnectionString())
            .Options;
        return new KareerOpsDbContext(options);
    }
}
#pragma warning restore CA1001

public sealed class KareerOpsApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:KareerOps"] = connectionString
            });
        });
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<KareerOpsDbContext>>();
            services.AddDbContext<KareerOpsDbContext>(options => options.UseSqlServer(connectionString));
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthenticationHandler.TestScheme;
                options.DefaultChallengeScheme = TestAuthenticationHandler.TestScheme;
            }).AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(TestAuthenticationHandler.TestScheme, _ => { });
        });
    }
}

public sealed class TestAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string TestScheme = "IntegrationTest";
    public const string UserIdHeader = "X-Test-User-Id";

    public TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var userId = Request.Headers[UserIdHeader].FirstOrDefault();
        if (!Guid.TryParse(userId, out _))
        {
            return Task.FromResult(AuthenticateResult.Fail("A valid test user identifier is required."));
        }

        var identity = new ClaimsIdentity(
            [new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, userId)],
            TestScheme);
        var principal = new ClaimsPrincipal(identity);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, TestScheme)));
    }
}
