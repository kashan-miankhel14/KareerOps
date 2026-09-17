using KareerOps.CoreApi.Profile;
using KareerOps.CoreApi.Resumes;
using KareerOps.CoreApi.Truth;

namespace KareerOps.CoreApi.Tests;

public sealed class ResumeArtifactRendererTests
{
    private const string Template = "\\documentclass{article}\n\\pdfgentounicode=1\n{{HEADER}}\n{{CONTENT}}";

    [Fact]
    public void RenderBuildsAtsTextAndPreservesEvidenceLinks()
    {
        var evidenceId = Guid.NewGuid();
        var skill = CreateClaim(ClaimType.Skill, "C# & .NET", "C# & .NET", evidenceId);
        var project = CreateClaim(ClaimType.Project, "KareerOps", "Built a tenant-safe API with 99% uptime", evidenceId);
        var profile = new CandidateProfile { Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), OwnerUserId = Guid.NewGuid(), DisplayName = "Kashan Saeed", Headline = "Backend engineer" };

        var result = new ResumeArtifactRenderer(Template).Render(profile, "Backend Engineer", [skill, project]);

        Assert.Contains("\\pdfgentounicode=1", result.LatexSource, StringComparison.Ordinal);
        Assert.Contains("C\\# \\& .NET", result.LatexSource, StringComparison.Ordinal);
        Assert.Contains("Technical Skills: C# & .NET", result.AtsPlainText, StringComparison.Ordinal);
        Assert.Equal(2, result.ClaimUsages.Count);
        Assert.All(result.ClaimUsages, usage => Assert.Contains(evidenceId, usage.EvidenceIds));
    }

    [Fact]
    public void RenderRejectsATemplateWithoutUnicodeTextMapping()
    {
        var profile = new CandidateProfile { Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), OwnerUserId = Guid.NewGuid(), DisplayName = "Kashan Saeed" };

        Assert.Throws<InvalidOperationException>(() => new ResumeArtifactRenderer("{{HEADER}}{{CONTENT}}").Render(profile, null, []));
    }

    private static Claim CreateClaim(ClaimType type, string subject, string value, Guid evidenceId) => new()
    {
        Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), OwnerUserId = Guid.NewGuid(), Type = type,
        Subject = subject, NormalizedValue = value, Status = ClaimStatus.Verified,
        EvidenceLinks = [new ClaimEvidence
        {
            ClaimId = Guid.NewGuid(), EvidenceId = evidenceId,
            Evidence = new Evidence { Id = evidenceId, TenantId = Guid.NewGuid(), OwnerUserId = Guid.NewGuid(), Type = EvidenceType.ProjectRecord, Description = "Verified project evidence", Status = EvidenceStatus.Verified }
        }]
    };
}
