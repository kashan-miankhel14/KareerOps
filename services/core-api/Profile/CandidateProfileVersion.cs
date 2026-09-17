namespace KareerOps.CoreApi.Profile;

public sealed class CandidateProfileVersion
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid ProfileId { get; init; }

    public int VersionNumber { get; init; }

    public required string DisplayName { get; init; }

    public string? Headline { get; init; }

    public Guid CreatedByUserId { get; init; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
