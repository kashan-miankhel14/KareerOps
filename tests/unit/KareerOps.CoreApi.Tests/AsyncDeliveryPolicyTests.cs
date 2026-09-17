using KareerOps.CoreApi.Workflow;

namespace KareerOps.CoreApi.Tests;

public sealed class AsyncDeliveryPolicyTests
{
    [Fact]
    public void FailureUsesBoundedBackoffBeforeDeadLettering()
    {
        var messageId = Guid.Parse("a6d6a54c-8131-4c2c-98a6-f1f7cdb22710");
        var now = DateTimeOffset.UtcNow;

        var first = AsyncDeliveryPolicy.OnFailure(messageId, 0, now);
        var fourth = AsyncDeliveryPolicy.OnFailure(messageId, 3, now);
        var fifth = AsyncDeliveryPolicy.OnFailure(messageId, 4, now);

        Assert.Equal(1, first.AttemptCount);
        Assert.False(first.DeadLetter);
        Assert.True(first.AvailableAt > now);
        Assert.Equal(4, fourth.AttemptCount);
        Assert.False(fourth.DeadLetter);
        Assert.Equal(5, fifth.AttemptCount);
        Assert.True(fifth.DeadLetter);
        Assert.Equal(now, fifth.AvailableAt);
    }
}
