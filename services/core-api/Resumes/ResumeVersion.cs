namespace KareerOps.CoreApi.Resumes;

public sealed class ResumeVersion
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public Guid VariantId { get; init; }

    public Guid ProfileVersionId { get; init; }

    public int VersionNumber { get; init; }

    public required string TemplateId { get; init; }

    public required string ContentJson { get; init; }

    public required string LatexSource { get; init; }

    public required string AtsPlainText { get; init; }

    public DateTimeOffset GeneratedAt { get; init; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; init; } = [];

    public ICollection<ResumeClaimLink> ClaimLinks { get; init; } = new List<ResumeClaimLink>();
}

public sealed class ResumeClaimLink
{
    public Guid ResumeVersionId { get; init; }

    public Guid ClaimId { get; init; }

    public ResumeSection Section { get; init; }

    public required string RenderedText { get; init; }

    public required string EvidenceIdsJson { get; init; }

    public ResumeVersion? ResumeVersion { get; init; }
}

public enum ResumeSection
{
    Summary,
    Skills,
    Experience,
    Projects,
    Education,
    Certifications
}
