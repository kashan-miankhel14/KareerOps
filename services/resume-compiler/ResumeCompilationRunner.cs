using System.Diagnostics;
using System.Text;
using KareerOps.CoreApi.Persistence;
using KareerOps.CoreApi.Resumes;
using KareerOps.CoreApi.Workflow;
using Microsoft.EntityFrameworkCore;

namespace KareerOps.ResumeCompiler;

public sealed class ResumeCompilationRunner(string connectionString, string artifactRoot)
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan ProcessTimeout = TimeSpan.FromMinutes(2);

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var processed = await ProcessOneAsync(cancellationToken);
            if (!processed)
            {
                try
                {
                    await Task.Delay(PollInterval, cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }
    }

    private async Task<bool> ProcessOneAsync(CancellationToken cancellationToken)
    {
        await using var dbContext = CreateDbContext();
        var now = DateTimeOffset.UtcNow;
        var candidate = await dbContext.ResumeCompilationJobs.AsNoTracking()
            .Where(job => (job.Status == ResumeCompilationStatus.Queued || job.Status == ResumeCompilationStatus.Failed)
                && job.AvailableAt <= now && job.AttemptCount < AsyncDeliveryPolicy.MaxAttempts)
            .OrderBy(job => job.AvailableAt)
            .Select(job => new { job.Id, job.AttemptCount })
            .FirstOrDefaultAsync(cancellationToken);
        if (candidate is null) return false;

        var claimed = await dbContext.ResumeCompilationJobs
            .Where(job => job.Id == candidate.Id
                && (job.Status == ResumeCompilationStatus.Queued || job.Status == ResumeCompilationStatus.Failed)
                && job.AttemptCount == candidate.AttemptCount)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(job => job.Status, ResumeCompilationStatus.Processing)
                .SetProperty(job => job.StartedAt, now)
                .SetProperty(job => job.AttemptCount, candidate.AttemptCount + 1), cancellationToken);
        if (claimed == 0) return true;

        var job = await dbContext.ResumeCompilationJobs.SingleAsync(item => item.Id == candidate.Id, cancellationToken);
        var version = await dbContext.ResumeVersions.AsNoTracking().SingleAsync(item => item.Id == job.ResumeVersionId && item.TenantId == job.TenantId && item.OwnerUserId == job.OwnerUserId, cancellationToken);
        var temporaryDirectory = Path.Combine(Path.GetTempPath(), $"kareerops-resume-{job.Id:N}");
        Directory.CreateDirectory(temporaryDirectory);
        try
        {
            var latexPath = Path.Combine(temporaryDirectory, "resume.tex");
            var pdfPath = Path.Combine(temporaryDirectory, "resume.pdf");
            var textPath = Path.Combine(temporaryDirectory, "resume.txt");
            await File.WriteAllTextAsync(latexPath, version.LatexSource, Encoding.UTF8, cancellationToken);
            await RunProcessAsync("pdflatex", ["-interaction=nonstopmode", "-halt-on-error", "-output-directory", temporaryDirectory, latexPath], temporaryDirectory, cancellationToken);
            await RunProcessAsync("pdftotext", ["-layout", pdfPath, textPath], temporaryDirectory, cancellationToken);
            var atsText = await File.ReadAllTextAsync(textPath, cancellationToken);
            if (string.IsNullOrWhiteSpace(atsText)) throw new InvalidOperationException("pdftotext produced an empty ATS text projection.");

            var relativeKey = Path.Combine(job.TenantId.ToString("N"), job.OwnerUserId.ToString("N"), "resumes", $"{version.Id:N}.pdf");
            var destination = Path.Combine(artifactRoot, relativeKey);
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(pdfPath, destination, overwrite: true);
            var completedAt = DateTimeOffset.UtcNow;
            job.Status = ResumeCompilationStatus.Completed;
            job.CompletedAt = completedAt;
            job.ArtifactStorageKey = relativeKey.Replace(Path.DirectorySeparatorChar, '/');
            job.LastError = null;
            dbContext.OutboxMessages.Add(OutboxMessageFactory.Create(job.TenantId, job.OwnerUserId, "kareerops.resume.compiled.v1", "resume-compiler", new { resumeVersionId = version.Id, compilationJobId = job.Id, artifactStorageKey = job.ArtifactStorageKey }, correlationId: version.Id, occurredAt: completedAt));
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            var failureAt = DateTimeOffset.UtcNow;
            var decision = AsyncDeliveryPolicy.OnFailure(job.Id, job.AttemptCount - 1, failureAt);
            job.Status = decision.DeadLetter ? ResumeCompilationStatus.DeadLettered : ResumeCompilationStatus.Failed;
            job.AvailableAt = decision.AvailableAt;
            job.LastError = exception.Message[..Math.Min(exception.Message.Length, 4000)];
            await dbContext.SaveChangesAsync(cancellationToken);
            Console.Error.WriteLine($"Resume compilation job {job.Id} failed (attempt {decision.AttemptCount}): {job.LastError}");
            return true;
        }
        finally
        {
            try { Directory.Delete(temporaryDirectory, recursive: true); } catch { /* best effort cleanup */ }
        }
    }

    private static async Task RunProcessAsync(string fileName, IReadOnlyList<string> arguments, string workingDirectory, CancellationToken cancellationToken)
    {
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };
        foreach (var argument in arguments) process.StartInfo.ArgumentList.Add(argument);
        if (!process.Start()) throw new InvalidOperationException($"Could not start {fileName}.");
        var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);
        try
        {
            await process.WaitForExitAsync(cancellationToken).WaitAsync(ProcessTimeout, cancellationToken);
        }
        catch (TimeoutException)
        {
            try { process.Kill(entireProcessTree: true); } catch { /* best effort cleanup */ }
            throw new InvalidOperationException($"{fileName} exceeded the two-minute compiler timeout.");
        }
        var output = await outputTask;
        var error = await errorTask;
        if (process.ExitCode != 0) throw new InvalidOperationException($"{fileName} failed with exit code {process.ExitCode}: {error}\n{output}");
    }

    private KareerOpsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<KareerOpsDbContext>().UseSqlServer(connectionString).Options;
        return new KareerOpsDbContext(options);
    }
}
