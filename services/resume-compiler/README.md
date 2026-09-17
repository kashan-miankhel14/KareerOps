# KareerOps Resume Compiler

This is an isolated worker boundary for turning a stored, immutable LaTeX resume version into a PDF. The Core API never executes TeX. The worker claims queued `resume.resume_compilation_jobs` rows, runs `pdflatex` and `pdftotext` without a shell, validates that the extracted text is non-empty, and writes the PDF under a tenant and owner storage key.

## Local run

The worker requires the same `ConnectionStrings__KareerOps` value as the API and a writable `RESUME_ARTIFACT_ROOT`. The container runs as uid 10001 and has no shell-based command execution. The local host in this repository does not include `pdflatex`; use the Docker image for a real compile:

```bash
docker build -f services/resume-compiler/Dockerfile -t kareerops-resume-compiler .
docker run --rm \
  -e ConnectionStrings__KareerOps="..." \
  -v kareerops-resume-artifacts:/var/lib/kareerops/artifacts \
  kareerops-resume-compiler
```

The worker retries a failed job with bounded exponential backoff and dead-letters it after five attempts. A successful compile emits `kareerops.resume.compiled.v1`; the PDF key is tenant-scoped and contains no user-controlled path segment.
