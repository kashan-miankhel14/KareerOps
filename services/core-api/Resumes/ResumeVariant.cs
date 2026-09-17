namespace KareerOps.CoreApi.Resumes;

public sealed class ResumeVariant
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public required string Name { get; set; }

    public string? TargetRole { get; set; }

    public required string TemplateId { get; init; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; init; } = [];
}
