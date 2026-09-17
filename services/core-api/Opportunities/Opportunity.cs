namespace KareerOps.CoreApi.Opportunities;

public sealed class Opportunity
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid OwnerUserId { get; init; }

    public required string Title { get; set; }

    public required string CompanyName { get; set; }

    public string? Location { get; set; }

    public required string Description { get; set; }

    public string? SourceUrl { get; set; }

    public OpportunitySourceType SourceType { get; init; } = OpportunitySourceType.ManualEntry;

    public OpportunityNormalizationStatus NormalizationStatus { get; set; } = OpportunityNormalizationStatus.UserConfirmed;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; init; } = [];
}

public enum OpportunitySourceType
{
    ManualEntry
}

public enum OpportunityNormalizationStatus
{
    UserConfirmed,
    NeedsReview
}
