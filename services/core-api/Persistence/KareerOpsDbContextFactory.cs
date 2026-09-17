using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KareerOps.CoreApi.Persistence;

public sealed class KareerOpsDbContextFactory : IDesignTimeDbContextFactory<KareerOpsDbContext>
{
    public KareerOpsDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__KareerOps");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set ConnectionStrings__KareerOps before running Entity Framework commands.");
        }

        var options = new DbContextOptionsBuilder<KareerOpsDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new KareerOpsDbContext(options);
    }
}
