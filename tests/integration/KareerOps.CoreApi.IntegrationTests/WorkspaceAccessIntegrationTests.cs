using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Tenants;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;

namespace KareerOps.CoreApi.IntegrationTests;

[Trait("Category", "Integration")]
public sealed class WorkspaceAccessIntegrationTests : IAsyncLifetime
{
    private readonly MsSqlContainer database = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest")
        .Build();

    public async Task InitializeAsync()
    {
        await database.StartAsync();

        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();
    }

    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task ReturnsOnlyTheUsersActiveWorkspace()
    {
        var kashanUserId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();
        var kashanWorkspaceId = Guid.NewGuid();
        var otherWorkspaceId = Guid.NewGuid();

        await using (var dbContext = CreateDbContext())
        {
            dbContext.TenantWorkspaces.AddRange(
                new TenantWorkspace { Id = kashanWorkspaceId, Name = "Kashan Career Workspace" },
                new TenantWorkspace { Id = otherWorkspaceId, Name = "Other Career Workspace" });
            dbContext.WorkspaceMemberships.AddRange(
                new WorkspaceMembership { Id = Guid.NewGuid(), TenantId = kashanWorkspaceId, UserId = kashanUserId },
                new WorkspaceMembership { Id = Guid.NewGuid(), TenantId = otherWorkspaceId, UserId = anotherUserId },
                new WorkspaceMembership
                {
                    Id = Guid.NewGuid(),
                    TenantId = otherWorkspaceId,
                    UserId = kashanUserId,
                    Status = MembershipStatus.Revoked
                });
            await dbContext.SaveChangesAsync();
        }

        await using var assertionContext = CreateDbContext();
        var accessService = new WorkspaceAccessService(assertionContext);

        var defaultWorkspace = await accessService.GetCurrentWorkspaceAsync(kashanUserId, null, CancellationToken.None);
        var selectedOtherWorkspace = await accessService.GetCurrentWorkspaceAsync(
            kashanUserId,
            otherWorkspaceId.ToString(),
            CancellationToken.None);

        Assert.NotNull(defaultWorkspace);
        Assert.Equal(kashanWorkspaceId, defaultWorkspace.Id);
        Assert.Equal("Kashan Career Workspace", defaultWorkspace.Name);
        Assert.Null(selectedOtherWorkspace);
    }

    private KareerOpsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<KareerOpsDbContext>()
            .UseSqlServer(database.GetConnectionString())
            .Options;

        return new KareerOpsDbContext(options);
    }
}
