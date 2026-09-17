# New resume worker had no restored assets

**Status:** Resolved

## Observed evidence

The first solution build after adding `services/resume-compiler` failed with `NETSDK1004` because its `obj/project.assets.json` file did not exist.

## Root cause

The new project had not yet participated in a NuGet restore. The existing API and test projects already had assets, so only the new worker failed.

## Correction

Restore the solution after adding a project, then use the normal no-restore build gate:

```bash
dotnet restore KareerOps.sln
dotnet build KareerOps.sln --configuration Release --no-restore
```

## Verification

The solution build is rerun with the worker project included.

## Prevention

The project-addition checklist now treats `dotnet restore KareerOps.sln` as required before the first `--no-restore` build.
