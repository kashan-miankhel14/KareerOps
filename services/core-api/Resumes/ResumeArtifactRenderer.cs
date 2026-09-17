using System.Text;
using System.Text.Json;
using KareerOps.CoreApi.Profile;
using KareerOps.CoreApi.Truth;

namespace KareerOps.CoreApi.Resumes;

public sealed class ResumeArtifactRenderer(string templateSource)
{
    public const string TemplateId = "jakes-ats-v1";

    public ResumeArtifactDraft Render(CandidateProfile profile, string? targetRole, IReadOnlyCollection<Claim> permittedClaims)
    {
        ResumeAtsPolicy.ValidateTemplate(templateSource);
        var usages = new List<ResumeClaimUsage>();
        var content = new StringBuilder();
        var plainText = new List<string> { profile.DisplayName };
        if (!string.IsNullOrWhiteSpace(profile.Headline)) plainText.Add(profile.Headline);

        AddSummary(profile, permittedClaims, content, plainText, usages);
        AddSkills(permittedClaims, content, plainText, usages);
        AddClaimSection("Experience", ResumeSection.Experience, ClaimType.Employment, permittedClaims, content, plainText, usages);
        AddClaimSection("Projects", ResumeSection.Projects, ClaimType.Project, permittedClaims, content, plainText, usages);
        AddClaimSection("Education", ResumeSection.Education, ClaimType.Education, permittedClaims, content, plainText, usages);
        AddClaimSection("Certifications", ResumeSection.Certifications, ClaimType.Certification, permittedClaims, content, plainText, usages);

        var header = new StringBuilder()
            .AppendLine("\\begin{center}")
            .Append("  \\textbf{\\Huge \\scshape ").Append(LatexEscaper.Escape(profile.DisplayName)).AppendLine("} \\\\ ")
            .AppendLine("  \\vspace{1pt}");
        if (!string.IsNullOrWhiteSpace(profile.Headline))
        {
            header.Append("  \\small ").AppendLine(LatexEscaper.Escape(profile.Headline));
        }
        header.AppendLine("\\end{center}");

        var latexSource = templateSource.Replace("{{HEADER}}", header.ToString(), StringComparison.Ordinal)
            .Replace("{{CONTENT}}", content.ToString(), StringComparison.Ordinal);
        ResumeAtsPolicy.ValidateArtifact(latexSource, plainText);
        var structured = new ResumeStructuredContent(
            TemplateId,
            profile.DisplayName,
            profile.Headline,
            targetRole,
            usages.Select(usage => new ResumeStructuredLine(usage.Section, usage.RenderedText, usage.ClaimId)).ToList());

        return new ResumeArtifactDraft(latexSource, string.Join(Environment.NewLine, plainText), JsonSerializer.Serialize(structured), usages);
    }

    private static void AddSummary(CandidateProfile profile, IReadOnlyCollection<Claim> claims, StringBuilder content, List<string> plainText, List<ResumeClaimUsage> usages)
    {
        var summaries = claims.Where(claim => claim.Type == ClaimType.ProfessionalSummary).OrderBy(claim => claim.NormalizedValue, StringComparer.OrdinalIgnoreCase).ToList();
        if (summaries.Count == 0) return;
        content.AppendLine("\\section{Professional Summary}").AppendLine("\\resumeItemListStart");
        foreach (var claim in summaries)
        {
            var text = claim.NormalizedValue;
            content.Append("  \\resumeItem{").Append(LatexEscaper.Escape(text)).AppendLine("}");
            plainText.Add(text);
            usages.Add(new ResumeClaimUsage(claim.Id, ResumeSection.Summary, text, GetVerifiedEvidenceIds(claim)));
        }
        content.AppendLine("\\resumeItemListEnd");
    }

    private static void AddSkills(IReadOnlyCollection<Claim> claims, StringBuilder content, List<string> plainText, List<ResumeClaimUsage> usages)
    {
        var skills = claims.Where(claim => claim.Type == ClaimType.Skill).OrderBy(claim => claim.NormalizedValue, StringComparer.OrdinalIgnoreCase).ToList();
        if (skills.Count == 0) return;
        var text = string.Join(", ", skills.Select(claim => claim.NormalizedValue));
        content.AppendLine("\\section{Technical Skills}")
            .AppendLine("\\begin{itemize}[leftmargin=0.15in, label={}]")
            .Append("  \\small{\\item{\\textbf{Skills}{: ").Append(LatexEscaper.Escape(text)).AppendLine("}}}")
            .AppendLine("\\end{itemize}");
        plainText.Add($"Technical Skills: {text}");
        foreach (var skill in skills)
        {
            usages.Add(new ResumeClaimUsage(skill.Id, ResumeSection.Skills, skill.NormalizedValue, GetVerifiedEvidenceIds(skill)));
        }
    }

    private static void AddClaimSection(string heading, ResumeSection section, ClaimType type, IReadOnlyCollection<Claim> claims, StringBuilder content, List<string> plainText, List<ResumeClaimUsage> usages)
    {
        var sectionClaims = claims.Where(claim => claim.Type == type).OrderBy(claim => claim.Subject, StringComparer.OrdinalIgnoreCase).ToList();
        if (sectionClaims.Count == 0) return;
        content.Append("\\section{").Append(heading).AppendLine("}").AppendLine("\\resumeItemListStart");
        foreach (var claim in sectionClaims)
        {
            var text = claim.Subject.Equals(claim.NormalizedValue, StringComparison.OrdinalIgnoreCase)
                ? claim.Subject
                : $"{claim.Subject}: {claim.NormalizedValue}";
            content.Append("  \\resumeItem{").Append(LatexEscaper.Escape(text)).AppendLine("}");
            plainText.Add(text);
            usages.Add(new ResumeClaimUsage(claim.Id, section, text, GetVerifiedEvidenceIds(claim)));
        }
        content.AppendLine("\\resumeItemListEnd");
    }

    private static List<Guid> GetVerifiedEvidenceIds(Claim claim) => claim.EvidenceLinks
        .Where(link => link.Evidence.Status == EvidenceStatus.Verified)
        .Select(link => link.EvidenceId)
        .OrderBy(id => id)
        .ToList();
}

public sealed record ResumeArtifactDraft(string LatexSource, string AtsPlainText, string ContentJson, IReadOnlyCollection<ResumeClaimUsage> ClaimUsages);
public sealed record ResumeClaimUsage(Guid ClaimId, ResumeSection Section, string RenderedText, IReadOnlyCollection<Guid> EvidenceIds);
public sealed record ResumeStructuredContent(string TemplateId, string DisplayName, string? Headline, string? TargetRole, IReadOnlyCollection<ResumeStructuredLine> Lines);
public sealed record ResumeStructuredLine(ResumeSection Section, string Text, Guid ClaimId);

public static class LatexEscaper
{
    public static string Escape(string value)
    {
        var escaped = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            escaped.Append(character switch
            {
                '\\' => "\\textbackslash{}",
                '{' => "\\{",
                '}' => "\\}",
                '$' => "\\$",
                '&' => "\\&",
                '#' => "\\#",
                '%' => "\\%",
                '_' => "\\_",
                '^' => "\\textasciicircum{}",
                '~' => "\\textasciitilde{}",
                _ => character.ToString()
            });
        }
        return escaped.ToString();
    }
}

public static class ResumeAtsPolicy
{
    public static void ValidateTemplate(string templateSource)
    {
        if (!templateSource.Contains("\\pdfgentounicode=1", StringComparison.Ordinal) || !templateSource.Contains("{{HEADER}}", StringComparison.Ordinal) || !templateSource.Contains("{{CONTENT}}", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The resume template is missing required ATS text mapping or KareerOps placeholders.");
        }
    }

    public static void ValidateArtifact(string latexSource, IReadOnlyCollection<string> plainText)
    {
        if (latexSource.Contains("\\includegraphics", StringComparison.OrdinalIgnoreCase) || plainText.Count == 0 || plainText.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidOperationException("The generated resume violates the ATS-safe artifact policy.");
        }
    }
}
