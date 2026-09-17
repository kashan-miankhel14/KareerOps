using System.Security.Claims;

namespace KareerOps.CoreApi.Tenants;

public static class AuthenticatedUser
{
    public static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId)
    {
        var subject = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        return Guid.TryParse(subject, out userId);
    }
}
