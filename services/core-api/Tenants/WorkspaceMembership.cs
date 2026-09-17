namespace KareerOps.CoreApi.Tenants;

public sealed class WorkspaceMembership
{
    public Guid Id { get; init; }

    public Guid TenantId { get; init; }

    public Guid UserId { get; init; }

    public WorkspaceRole Role { get; init; } = WorkspaceRole.Owner;

    public MembershipStatus Status { get; init; } = MembershipStatus.Active;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public byte[] RowVersion { get; init; } = [];

    public TenantWorkspace Tenant { get; init; } = null!;
}

public enum WorkspaceRole
{
    Owner,
    Member,
    Advisor
}

public enum MembershipStatus
{
    Active,
    Revoked
}
