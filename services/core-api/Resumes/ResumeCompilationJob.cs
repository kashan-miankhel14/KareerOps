namespace KareerOps.CoreApi.Resumes;

public enum ResumeCompilationStatus
{
    Queued,
    Processing,
    Completed,
    Failed,
    DeadLettered
}

public sealed class ResumeCompilationJob
{
    public Guid Id { get; init; }
    public Guid TenantId { get; init; }
    public Guid OwnerUserId { get; init; }
    public Guid ResumeVersionId { get; init; }
    public ResumeCompilationStatus Status { get; set; } = ResumeCompilationStatus.Queued;
    public DateTimeOffset QueuedAt { get; init; }
    public DateTimeOffset AvailableAt { get; set; }
    public int AttemptCount { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string? ArtifactStorageKey { get; set; }
    public string? LastError { get; set; }
    public byte[] RowVersion { get; init; } = [];
}
