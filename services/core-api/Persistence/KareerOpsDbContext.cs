using KareerOps.CoreApi.Actions;
using KareerOps.CoreApi.Applications;
using KareerOps.CoreApi.Matching;
using KareerOps.CoreApi.Opportunities;
using KareerOps.CoreApi.Profile;
using KareerOps.CoreApi.Resumes;
using KareerOps.CoreApi.Tenants;
using KareerOps.CoreApi.Truth;
using KareerOps.CoreApi.Workflow;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.CoreApi.Persistence;

public sealed class KareerOpsDbContext(DbContextOptions<KareerOpsDbContext> options) : DbContext(options)
{
    public DbSet<TenantWorkspace> TenantWorkspaces => Set<TenantWorkspace>();

    public DbSet<WorkspaceMembership> WorkspaceMemberships => Set<WorkspaceMembership>();

    public DbSet<CandidateProfile> CandidateProfiles => Set<CandidateProfile>();

    public DbSet<CandidateProfileVersion> CandidateProfileVersions => Set<CandidateProfileVersion>();

    public DbSet<Evidence> EvidenceItems => Set<Evidence>();

    public DbSet<Claim> Claims => Set<Claim>();

    public DbSet<ClaimEvidence> ClaimEvidenceLinks => Set<ClaimEvidence>();

    public DbSet<ClaimVerification> ClaimVerifications => Set<ClaimVerification>();

    public DbSet<TruthAuditEntry> TruthAuditEntries => Set<TruthAuditEntry>();

    public DbSet<Opportunity> Opportunities => Set<Opportunity>();

    public DbSet<FitAssessment> FitAssessments => Set<FitAssessment>();

    public DbSet<FitExplanation> FitExplanations => Set<FitExplanation>();

    public DbSet<ActionItem> ActionItems => Set<ActionItem>();

    public DbSet<ResumeVariant> ResumeVariants => Set<ResumeVariant>();

    public DbSet<ResumeVersion> ResumeVersions => Set<ResumeVersion>();

    public DbSet<ResumeClaimLink> ResumeClaimLinks => Set<ResumeClaimLink>();

    public DbSet<CareerApplication> CareerApplications => Set<CareerApplication>();

    public DbSet<ApplicationStateHistory> ApplicationStateHistories => Set<ApplicationStateHistory>();

    public DbSet<ApprovalRequest> ApprovalRequests => Set<ApprovalRequest>();

    public DbSet<ApprovalDecision> ApprovalDecisions => Set<ApprovalDecision>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    public DbSet<NotificationRequest> NotificationRequests => Set<NotificationRequest>();

    public DbSet<ResumeCompilationJob> ResumeCompilationJobs => Set<ResumeCompilationJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TenantWorkspace>(entity =>
        {
            entity.ToTable("tenants", "identity");
            entity.HasKey(workspace => workspace.Id);
            entity.Property(workspace => workspace.Name).HasMaxLength(200).IsRequired();
            entity.Property(workspace => workspace.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(workspace => workspace.CreatedAt).HasPrecision(0);
            entity.Property(workspace => workspace.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<WorkspaceMembership>(entity =>
        {
            entity.ToTable("workspace_memberships", "identity");
            entity.HasKey(membership => membership.Id);
            entity.HasIndex(membership => new { membership.TenantId, membership.UserId }).IsUnique();
            entity.Property(membership => membership.Role).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(membership => membership.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(membership => membership.CreatedAt).HasPrecision(0);
            entity.Property(membership => membership.RowVersion).IsRowVersion();
            entity.HasOne(membership => membership.Tenant)
                .WithMany(workspace => workspace.Memberships)
                .HasForeignKey(membership => membership.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CandidateProfile>(entity =>
        {
            entity.ToTable("candidate_profiles", "profile");
            entity.HasKey(profile => profile.Id);
            entity.HasIndex(profile => new { profile.TenantId, profile.OwnerUserId }).IsUnique();
            entity.Property(profile => profile.DisplayName).HasMaxLength(200).IsRequired();
            entity.Property(profile => profile.Headline).HasMaxLength(500);
            entity.Property(profile => profile.CreatedAt).HasPrecision(0);
            entity.Property(profile => profile.UpdatedAt).HasPrecision(0);
            entity.Property(profile => profile.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<CandidateProfileVersion>(entity =>
        {
            entity.ToTable("candidate_profile_versions", "profile");
            entity.HasKey(version => version.Id);
            entity.HasIndex(version => new { version.ProfileId, version.VersionNumber }).IsUnique();
            entity.HasIndex(version => new { version.TenantId, version.ProfileId, version.CreatedAt });
            entity.Property(version => version.DisplayName).HasMaxLength(200).IsRequired();
            entity.Property(version => version.Headline).HasMaxLength(500);
            entity.Property(version => version.CreatedAt).HasPrecision(0);
            entity.HasOne<CandidateProfile>()
                .WithMany()
                .HasForeignKey(version => version.ProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Evidence>(entity =>
        {
            entity.ToTable("evidence", "profile");
            entity.HasKey(evidence => evidence.Id);
            entity.HasIndex(evidence => new { evidence.TenantId, evidence.OwnerUserId, evidence.Status });
            entity.Property(evidence => evidence.Type).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(evidence => evidence.Description).HasMaxLength(4000).IsRequired();
            entity.Property(evidence => evidence.SourceReference).HasMaxLength(2000);
            entity.Property(evidence => evidence.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(evidence => evidence.CapturedAt).HasPrecision(0);
            entity.Property(evidence => evidence.ValidFrom).HasPrecision(0);
            entity.Property(evidence => evidence.ValidTo).HasPrecision(0);
            entity.Property(evidence => evidence.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<Claim>(entity =>
        {
            entity.ToTable("claims", "profile");
            entity.HasKey(claim => claim.Id);
            entity.HasIndex(claim => new { claim.TenantId, claim.OwnerUserId, claim.Status });
            entity.Property(claim => claim.Type).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(claim => claim.Subject).HasMaxLength(300).IsRequired();
            entity.Property(claim => claim.NormalizedValue).HasMaxLength(2000).IsRequired();
            entity.Property(claim => claim.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(claim => claim.CreatedAt).HasPrecision(0);
            entity.Property(claim => claim.UpdatedAt).HasPrecision(0);
            entity.Property(claim => claim.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<ClaimEvidence>(entity =>
        {
            entity.ToTable("claim_evidence", "profile");
            entity.HasKey(link => new { link.ClaimId, link.EvidenceId });
            entity.HasOne(link => link.Claim).WithMany(claim => claim.EvidenceLinks)
                .HasForeignKey(link => link.ClaimId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(link => link.Evidence).WithMany()
                .HasForeignKey(link => link.EvidenceId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClaimVerification>(entity =>
        {
            entity.ToTable("claim_verifications", "profile");
            entity.HasKey(verification => verification.Id);
            entity.HasIndex(verification => new { verification.ClaimId, verification.RecordedAt });
            entity.Property(verification => verification.Method).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(verification => verification.Notes).HasMaxLength(2000).IsRequired();
            entity.Property(verification => verification.RecordedAt).HasPrecision(0);
            entity.HasOne(verification => verification.Claim).WithMany()
                .HasForeignKey(verification => verification.ClaimId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TruthAuditEntry>(entity =>
        {
            entity.ToTable("truth_audit_entries", "profile");
            entity.HasKey(entry => entry.Id);
            entity.HasIndex(entry => new { entry.TenantId, entry.EntityType, entry.EntityId, entry.OccurredAt });
            entity.Property(entry => entry.EntityType).HasMaxLength(80).IsRequired();
            entity.Property(entry => entry.Action).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(entry => entry.Reason).HasMaxLength(2000).IsRequired();
            entity.Property(entry => entry.OccurredAt).HasPrecision(0);
        });

        modelBuilder.Entity<Opportunity>(entity =>
        {
            entity.ToTable("opportunities", "opportunity");
            entity.HasKey(opportunity => opportunity.Id);
            entity.HasIndex(opportunity => new { opportunity.TenantId, opportunity.OwnerUserId, opportunity.UpdatedAt });
            entity.Property(opportunity => opportunity.Title).HasMaxLength(300).IsRequired();
            entity.Property(opportunity => opportunity.CompanyName).HasMaxLength(300).IsRequired();
            entity.Property(opportunity => opportunity.Location).HasMaxLength(300);
            entity.Property(opportunity => opportunity.Description).HasMaxLength(20000).IsRequired();
            entity.Property(opportunity => opportunity.SourceUrl).HasMaxLength(2000);
            entity.Property(opportunity => opportunity.SourceType).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(opportunity => opportunity.NormalizationStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(opportunity => opportunity.CreatedAt).HasPrecision(0);
            entity.Property(opportunity => opportunity.UpdatedAt).HasPrecision(0);
            entity.Property(opportunity => opportunity.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<FitAssessment>(entity =>
        {
            entity.ToTable("fit_assessments", "matching");
            entity.HasKey(assessment => assessment.Id);
            entity.HasIndex(assessment => new { assessment.TenantId, assessment.OwnerUserId, assessment.OpportunityId, assessment.CreatedAt });
            entity.Property(assessment => assessment.EligibilityStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(assessment => assessment.Confidence).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(assessment => assessment.ScoringVersion).HasMaxLength(80).IsRequired();
            entity.Property(assessment => assessment.InputSnapshotJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(assessment => assessment.CreatedAt).HasPrecision(0);
            entity.Property(assessment => assessment.RowVersion).IsRowVersion();
            entity.HasOne<Opportunity>().WithMany().HasForeignKey(assessment => assessment.OpportunityId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FitExplanation>(entity =>
        {
            entity.ToTable("fit_explanations", "matching");
            entity.HasKey(explanation => explanation.Id);
            entity.HasIndex(explanation => new { explanation.TenantId, explanation.AssessmentId, explanation.CreatedAt });
            entity.Property(explanation => explanation.Kind).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(explanation => explanation.Title).HasMaxLength(300).IsRequired();
            entity.Property(explanation => explanation.Detail).HasMaxLength(2000).IsRequired();
            entity.Property(explanation => explanation.CreatedAt).HasPrecision(0);
            entity.HasOne(explanation => explanation.Assessment).WithMany(assessment => assessment.Explanations).HasForeignKey(explanation => explanation.AssessmentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ActionItem>(entity =>
        {
            entity.ToTable("action_items", "workflow");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => new { item.TenantId, item.OwnerUserId, item.Status, item.CreatedAt });
            entity.HasIndex(item => new { item.TenantId, item.OwnerUserId, item.DeduplicationKey }).IsUnique();
            entity.Property(item => item.Type).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(item => item.Priority).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(item => item.Title).HasMaxLength(300).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(2000).IsRequired();
            entity.Property(item => item.RelatedEntityType).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(item => item.Source).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(item => item.DeduplicationKey).HasMaxLength(300).IsRequired();
            entity.Property(item => item.CreatedAt).HasPrecision(0);
            entity.Property(item => item.CompletedAt).HasPrecision(0);
            entity.Property(item => item.DueAt).HasPrecision(0);
            entity.Property(item => item.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<ResumeVariant>(entity =>
        {
            entity.ToTable("resume_variants", "resume");
            entity.HasKey(variant => variant.Id);
            entity.HasIndex(variant => new { variant.TenantId, variant.OwnerUserId, variant.UpdatedAt });
            entity.Property(variant => variant.Name).HasMaxLength(200).IsRequired();
            entity.Property(variant => variant.TargetRole).HasMaxLength(300);
            entity.Property(variant => variant.TemplateId).HasMaxLength(80).IsRequired();
            entity.Property(variant => variant.CreatedAt).HasPrecision(0);
            entity.Property(variant => variant.UpdatedAt).HasPrecision(0);
            entity.Property(variant => variant.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<ResumeVersion>(entity =>
        {
            entity.ToTable("resume_versions", "resume");
            entity.HasKey(version => version.Id);
            entity.HasIndex(version => new { version.VariantId, version.VersionNumber }).IsUnique();
            entity.HasIndex(version => new { version.TenantId, version.OwnerUserId, version.GeneratedAt });
            entity.Property(version => version.TemplateId).HasMaxLength(80).IsRequired();
            entity.Property(version => version.ContentJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(version => version.LatexSource).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(version => version.AtsPlainText).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(version => version.GeneratedAt).HasPrecision(0);
            entity.Property(version => version.RowVersion).IsRowVersion();
            entity.HasOne<ResumeVariant>().WithMany().HasForeignKey(version => version.VariantId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<CandidateProfileVersion>().WithMany().HasForeignKey(version => version.ProfileVersionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ResumeClaimLink>(entity =>
        {
            entity.ToTable("resume_claim_links", "resume");
            entity.HasKey(link => new { link.ResumeVersionId, link.ClaimId });
            entity.Property(link => link.Section).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(link => link.RenderedText).HasMaxLength(2000).IsRequired();
            entity.Property(link => link.EvidenceIdsJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.HasOne(link => link.ResumeVersion).WithMany(version => version.ClaimLinks).HasForeignKey(link => link.ResumeVersionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Claim>().WithMany().HasForeignKey(link => link.ClaimId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CareerApplication>(entity =>
        {
            entity.ToTable("applications", "application");
            entity.HasKey(application => application.Id);
            entity.HasIndex(application => new { application.TenantId, application.OwnerUserId, application.UpdatedAt });
            entity.HasIndex(application => new { application.TenantId, application.OwnerUserId, application.OpportunityId, application.Status });
            entity.Property(application => application.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(application => application.CreatedAt).HasPrecision(0);
            entity.Property(application => application.UpdatedAt).HasPrecision(0);
            entity.Property(application => application.AppliedAt).HasPrecision(0);
            entity.Property(application => application.RowVersion).IsRowVersion();
            entity.HasOne<Opportunity>().WithMany().HasForeignKey(application => application.OpportunityId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<ResumeVersion>().WithMany().HasForeignKey(application => application.ResumeVersionId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApplicationStateHistory>(entity =>
        {
            entity.ToTable("application_state_history", "application");
            entity.HasKey(history => history.Id);
            entity.HasIndex(history => new { history.TenantId, history.ApplicationId, history.OccurredAt });
            entity.Property(history => history.PreviousStatus).HasConversion<string>().HasMaxLength(40);
            entity.Property(history => history.NewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(history => history.Reason).HasMaxLength(2000).IsRequired();
            entity.Property(history => history.Source).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(history => history.OccurredAt).HasPrecision(0);
            entity.HasOne(history => history.Application).WithMany(application => application.StateHistory).HasForeignKey(history => history.ApplicationId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApprovalRequest>(entity =>
        {
            entity.ToTable("approval_requests", "application");
            entity.HasKey(request => request.Id);
            entity.HasIndex(request => new { request.TenantId, request.OwnerUserId, request.Status, request.ExpiresAt });
            entity.HasIndex(request => request.ApplicationId);
            entity.Property(request => request.Type).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(request => request.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(request => request.TargetFingerprint).HasMaxLength(128).IsRequired();
            entity.Property(request => request.RequestedAt).HasPrecision(0);
            entity.Property(request => request.ExpiresAt).HasPrecision(0);
            entity.Property(request => request.DecidedAt).HasPrecision(0);
            entity.Property(request => request.RowVersion).IsRowVersion();
            entity.HasOne<CareerApplication>().WithMany().HasForeignKey(request => request.ApplicationId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApprovalDecision>(entity =>
        {
            entity.ToTable("approval_decisions", "application");
            entity.HasKey(decision => decision.Id);
            entity.HasIndex(decision => new { decision.ApprovalRequestId, decision.OccurredAt });
            entity.Property(decision => decision.PreviousStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(decision => decision.NewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(decision => decision.Reason).HasMaxLength(2000).IsRequired();
            entity.Property(decision => decision.OccurredAt).HasPrecision(0);
            entity.HasOne(decision => decision.ApprovalRequest).WithMany(request => request.Decisions).HasForeignKey(decision => decision.ApprovalRequestId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable("outbox_messages", "workflow");
            entity.HasKey(message => message.Id);
            entity.HasIndex(message => new { message.Status, message.AvailableAt, message.OccurredAt });
            entity.HasIndex(message => message.EventId).IsUnique();
            entity.Property(message => message.EventType).HasMaxLength(200).IsRequired();
            entity.Property(message => message.Producer).HasMaxLength(120).IsRequired();
            entity.Property(message => message.PayloadJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(message => message.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(message => message.OccurredAt).HasPrecision(0);
            entity.Property(message => message.AvailableAt).HasPrecision(0);
            entity.Property(message => message.LockedAt).HasPrecision(0);
            entity.Property(message => message.ProcessedAt).HasPrecision(0);
            entity.Property(message => message.LastError).HasMaxLength(4000);
            entity.Property(message => message.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<InboxMessage>(entity =>
        {
            entity.ToTable("inbox_messages", "workflow");
            entity.HasKey(message => message.Id);
            entity.HasIndex(message => new { message.ConsumerName, message.EventId }).IsUnique();
            entity.HasIndex(message => new { message.TenantId, message.Status, message.ReceivedAt });
            entity.Property(message => message.ConsumerName).HasMaxLength(160).IsRequired();
            entity.Property(message => message.EventType).HasMaxLength(200).IsRequired();
            entity.Property(message => message.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(message => message.ReceivedAt).HasPrecision(0);
            entity.Property(message => message.ProcessedAt).HasPrecision(0);
            entity.Property(message => message.LastError).HasMaxLength(4000);
            entity.Property(message => message.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<NotificationRequest>(entity =>
        {
            entity.ToTable("notification_requests", "workflow");
            entity.HasKey(notification => notification.Id);
            entity.HasIndex(notification => new { notification.TenantId, notification.OwnerUserId, notification.Status, notification.CreatedAt });
            entity.Property(notification => notification.Type).HasMaxLength(120).IsRequired();
            entity.Property(notification => notification.Channel).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(notification => notification.Title).HasMaxLength(300).IsRequired();
            entity.Property(notification => notification.Body).HasMaxLength(4000).IsRequired();
            entity.Property(notification => notification.RelatedEntityType).HasMaxLength(80);
            entity.Property(notification => notification.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(notification => notification.CreatedAt).HasPrecision(0);
            entity.Property(notification => notification.AvailableAt).HasPrecision(0);
            entity.Property(notification => notification.DeliveredAt).HasPrecision(0);
            entity.Property(notification => notification.ReadAt).HasPrecision(0);
            entity.Property(notification => notification.LastError).HasMaxLength(4000);
            entity.Property(notification => notification.RowVersion).IsRowVersion();
        });

        modelBuilder.Entity<ResumeCompilationJob>(entity =>
        {
            entity.ToTable("resume_compilation_jobs", "resume");
            entity.HasKey(job => job.Id);
            entity.HasIndex(job => new { job.Status, job.AvailableAt, job.QueuedAt });
            entity.HasIndex(job => new { job.TenantId, job.OwnerUserId, job.ResumeVersionId }).IsUnique();
            entity.Property(job => job.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(job => job.QueuedAt).HasPrecision(0);
            entity.Property(job => job.AvailableAt).HasPrecision(0);
            entity.Property(job => job.StartedAt).HasPrecision(0);
            entity.Property(job => job.CompletedAt).HasPrecision(0);
            entity.Property(job => job.ArtifactStorageKey).HasMaxLength(500);
            entity.Property(job => job.LastError).HasMaxLength(4000);
            entity.Property(job => job.RowVersion).IsRowVersion();
            entity.HasOne<ResumeVersion>().WithMany().HasForeignKey(job => job.ResumeVersionId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
