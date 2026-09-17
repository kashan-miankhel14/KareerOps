using KareerOps.ResumeCompiler;

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__KareerOps");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Configure ConnectionStrings__KareerOps before starting the resume compiler.");
}

var artifactRoot = Environment.GetEnvironmentVariable("RESUME_ARTIFACT_ROOT") ?? "/var/lib/kareerops/artifacts";
var runner = new ResumeCompilationRunner(connectionString, artifactRoot);
using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

Console.WriteLine("KareerOps resume compiler started. Waiting for queued jobs.");
await runner.RunAsync(cancellation.Token);
