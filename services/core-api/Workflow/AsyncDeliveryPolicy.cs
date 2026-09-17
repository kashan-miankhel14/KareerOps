namespace KareerOps.CoreApi.Workflow;

public sealed record RetryDecision(int AttemptCount, bool DeadLetter, DateTimeOffset AvailableAt);

public static class AsyncDeliveryPolicy
{
    public const int MaxAttempts = 5;
    private static readonly TimeSpan MaximumDelay = TimeSpan.FromMinutes(15);

    public static RetryDecision OnFailure(Guid messageId, int previousAttemptCount, DateTimeOffset now)
    {
        var attemptCount = previousAttemptCount + 1;
        if (attemptCount >= MaxAttempts)
        {
            return new RetryDecision(attemptCount, true, now);
        }

        var exponentialSeconds = Math.Min(Math.Pow(2, attemptCount - 1) * 5, MaximumDelay.TotalSeconds);
        var jitterSeconds = (int)((uint)messageId.GetHashCode() % 4);
        return new RetryDecision(attemptCount, false, now.AddSeconds(exponentialSeconds + jitterSeconds));
    }
}
