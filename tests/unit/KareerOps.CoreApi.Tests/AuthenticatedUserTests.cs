using System.Security.Claims;
using KareerOps.CoreApi.Tenants;

namespace KareerOps.CoreApi.Tests;

public sealed class AuthenticatedUserTests
{
    [Fact]
    public void TryGetUserIdReadsTheSubjectClaim()
    {
        var userId = Guid.NewGuid();
        var principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", userId.ToString())], "test"));

        var resolved = AuthenticatedUser.TryGetUserId(principal, out var actual);

        Assert.True(resolved);
        Assert.Equal(userId, actual);
    }

    [Fact]
    public void TryGetUserIdRejectsAnInvalidSubjectClaim()
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", "invalid")], "test"));

        Assert.False(AuthenticatedUser.TryGetUserId(principal, out _));
    }
}
