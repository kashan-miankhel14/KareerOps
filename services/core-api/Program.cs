using KareerOps.CoreApi;
using KareerOps.CoreApi.Actions;
using KareerOps.CoreApi.Applications;
using KareerOps.CoreApi.Development;
using KareerOps.CoreApi.Matching;
using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Profile;
using KareerOps.CoreApi.Resumes;
using KareerOps.CoreApi.Opportunities;
using KareerOps.CoreApi.Tenants;
using KareerOps.CoreApi.Truth;
using KareerOps.CoreApi.Workflow;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("KareerOps");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Configure ConnectionStrings__KareerOps before starting the KareerOps Core API.");
}

var developmentAuthenticationEnabled = builder.Environment.IsDevelopment()
    && builder.Configuration.GetValue<bool>("DevelopmentAuth:Enabled");
var developmentUserId = builder.Configuration.GetValue<Guid?>("DevelopmentAuth:UserId") ?? Guid.Empty;

builder.Services.AddDbContext<KareerOpsDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddHealthChecks()
    .AddDbContextCheck<KareerOpsDbContext>(
        name: "sqlserver",
        tags: HealthCheckTags.Ready);
if (developmentAuthenticationEnabled)
{
    builder.Services.AddAuthentication(DevelopmentAuthenticationDefaults.Scheme)
        .AddScheme<DevelopmentAuthenticationOptions, DevelopmentAuthenticationHandler>(
            DevelopmentAuthenticationDefaults.Scheme,
            options => options.UserId = developmentUserId);
}
else
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Authentication:Jwt:Authority"];
        options.Audience = builder.Configuration["Authentication:Jwt:Audience"];
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
    });
}
builder.Services.AddAuthorization();
builder.Services.AddScoped<WorkspaceAccessService>();
builder.Services.AddScoped<ActiveWorkspaceResolver>();
builder.Services.AddSingleton<FitAssessmentCalculator>();
var resumeTemplatePath = Path.Combine(builder.Environment.ContentRootPath, "Resumes", "Templates", "jakes-ats-v1.tex");
builder.Services.AddSingleton(new ResumeArtifactRenderer(File.ReadAllText(resumeTemplatePath)));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => new ServiceInfo(
    Service: "KareerOps Core API",
    Version: "0.1.0",
    Phase: "phase-7-complete"));

app.MapHealthChecks("/health", new HealthCheckOptions
{
    // Liveness must stay independent of downstream services so an unhealthy
    // database does not cause the process to be restarted in a loop.
    Predicate = _ => false
});
app.MapHealthChecks("/ready", new HealthCheckOptions
{
    // Readiness is allowed to receive traffic only when SQL Server is reachable.
    Predicate = check => check.Tags.Contains("ready")
});

app.MapGet("/app", () => Results.Redirect("/app/index.html"));

app.MapProfileEndpoints();
app.MapEvidenceEndpoints();
app.MapClaimEndpoints();
app.MapOpportunityEndpoints();
app.MapFitAssessmentEndpoints();
app.MapActionEndpoints();
app.MapResumeEndpoints();
app.MapApplicationEndpoints();
app.MapApprovalEndpoints();
app.MapWorkflowEndpoints();
if (developmentAuthenticationEnabled)
{
    app.MapDevelopmentEndpoints();
}

var workspaceGroup = app.MapGroup("/api/v1/workspaces").RequireAuthorization();
workspaceGroup.MapGet("/current", async (
    HttpContext httpContext,
    WorkspaceAccessService workspaceAccess,
    CancellationToken cancellationToken) =>
{
    if (!AuthenticatedUser.TryGetUserId(httpContext.User, out var userId))
    {
        return Results.Unauthorized();
    }

    var selectedWorkspace = httpContext.Request.Headers[WorkspaceSelection.HeaderName].FirstOrDefault();

    if (!WorkspaceSelection.IsAbsentOrValid(selectedWorkspace))
    {
        return Results.BadRequest(new { detail = $"{WorkspaceSelection.HeaderName} must be a valid workspace identifier." });
    }

    var workspace = await workspaceAccess.GetCurrentWorkspaceAsync(userId, selectedWorkspace, cancellationToken);

    return workspace is null ? Results.Forbid() : Results.Ok(workspace);
});

app.MapFallbackToFile("/app/{*path:nonfile}", "app/index.html");

app.Run();

public partial class Program;

internal static class HealthCheckTags
{
    public static readonly string[] Ready = ["ready"];
}
