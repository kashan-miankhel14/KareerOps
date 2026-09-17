# Phase 5 — Versioned Resume Artifacts

**Status:** Complete

## Objective

Generate a truthful, versioned resume source artifact from current verified claims, preserve its evidence provenance, and establish the default visual and ATS policy.

## Template decision

KareerOps uses `jakes-ats-v1`, an attributed derivative of [Jake Gutierrez's Jake's Resume](https://github.com/jakegut/resume). The original repository is MIT licensed. Its license notice is preserved beside the template at `services/core-api/Resumes/Templates/LICENSE-JAKES-RESUME.md`.

The derivative preserves the strong editorial hierarchy, compact one-page rhythm, headings, and standard bullet style people recognize from Jake's format. It removes layout tables from generated content to keep the produced source single-column and predictable for applicant-tracking parsers.

## Implemented foundation

- `resume.resume_variants` stores tenant-owned variants and their target role;
- `resume.resume_versions` stores the immutable profile-version reference, template identifier, structured content, generated LaTeX source, ATS text projection, and version number;
- `resume.resume_claim_links` preserves each rendered claim line, section, and the verified evidence identifiers that supported it at generation time;
- `VersionedResumeArtifacts` is applied to local SQL Server 2025;
- `POST /api/v1/resumes/variants` creates a `jakes-ats-v1` variant;
- `POST /api/v1/resumes/variants/{id}/generate` creates a new immutable source artifact;
- `GET /api/v1/resumes/versions/{id}/manifest` returns the version, LaTeX source, plain-text ATS projection, and evidence links.

## Truth and ATS rules

- generation accepts only `Verified` claims that retain at least one `Verified` evidence record;
- a revoked evidence record removes its claim from later generated versions;
- user-provided text is escaped before it enters LaTeX;
- the template enables `\pdfgentounicode=1` for machine-readable PDF text;
- generated content uses real section headings and standard bullets; it contains no images, icons, columns, or graphics;
- each version retains a plain-text projection for automated content checks and a claim/evidence manifest; Version 1 lists generated versions in the Decision Studio while detailed manifest inspection remains an API capability.

PDF compilation is intentionally kept outside the API process. The next asynchronous worker phase will compile this stored LaTeX in an isolated TeX runtime, then verify the produced PDF with `pdftotext` before publishing it as a downloadable artifact. This prevents untrusted LaTeX from running inside the public API.

## Exit gate

An authenticated owner can create a resume variant and generate an immutable Jake-derived LaTeX artifact from current verified evidence. A later revocation cannot alter the historic artifact, and cannot enter a newly generated one. Each rendered claim can be traced to its evidence snapshot. A foreign or revoked workspace cannot retrieve the artifact manifest.

## Acceptance evidence

On 2026-09-17:

- `dotnet build KareerOps.sln --configuration Release --no-restore` passed with zero warnings;
- unit tests passed: 13 passed, 0 failed;
- Docker-backed SQL Server integration tests passed: 2 passed, 0 failed;
- local `KareerOps.__EFMigrationsHistory` includes `20260917051215_VersionedResumeArtifacts`.

The integration test verifies that a revoked project claim is absent from generated ATS text, a current verified Docker claim is present, and the generated manifest contains that claim's evidence identifier.
