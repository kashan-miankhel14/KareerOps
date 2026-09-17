namespace KareerOps.CoreApi.Tenants;

public sealed class TenantWorkspace
{
    public Guid Id { get; init; }

    public required string Name { get; init; }

    public TenantStatus Status { get; init; } = TenantStatus.Active;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; init; } = [];

    public ICollection<WorkspaceMembership> Memberships { get; init; } = new List<WorkspaceMembership>();
}

public enum TenantStatus
{
    Active,
    Suspended,
    Closed
}
