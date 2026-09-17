using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace KareerOps.CoreApi.Development;

public static class DevelopmentAuthenticationDefaults
{
    public const string Scheme = "KareerOpsDevelopment";
}

public sealed class DevelopmentAuthenticationOptions : AuthenticationSchemeOptions
{
    public Guid UserId { get; set; }
}

public sealed class DevelopmentAuthenticationHandler(
    IOptionsMonitor<DevelopmentAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<DevelopmentAuthenticationOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (Options.UserId == Guid.Empty)
        {
            return Task.FromResult(AuthenticateResult.Fail("Development authentication requires a configured user identifier."));
        }

        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, Options.UserId.ToString()),
                new Claim("sub", Options.UserId.ToString()),
                new Claim(ClaimTypes.Name, "Kashan Saeed")
            ],
            DevelopmentAuthenticationDefaults.Scheme);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, DevelopmentAuthenticationDefaults.Scheme);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
