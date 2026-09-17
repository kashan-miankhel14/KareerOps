using KareerOps.CoreApi;

namespace KareerOps.CoreApi.Tests;

public sealed class ServiceInfoTests
{
    [Fact]
    public void MetadataIdentifiesTheCoreApiAndImplementedPhase()
    {
        var metadata = new ServiceInfo("KareerOps Core API", "0.1.0", "phase-7-complete");

        Assert.Equal("KareerOps Core API", metadata.Service);
        Assert.Equal("phase-7-complete", metadata.Phase);
    }
}
