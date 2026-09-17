# Resume worker image pull was deferred

**Status:** Deferred (environmental)

## Observed evidence

`docker compose --profile worker build resume-compiler` spent about 110 seconds downloading the .NET SDK layers from the container registry and had not reached the Dockerfile build steps. The local verification run canceled the pull to avoid an unbounded wait.

## Root cause

The host's registry transfer rate was too slow for a useful completion within this verification window. No Dockerfile or .NET compilation error was reported.

## Correction

The worker project was independently restored and compiled with `dotnet build`, and the Compose definition was validated with `docker compose config --quiet`. The image can be built later when the registry cache or network is available.

## Verification

The solution build and all 24 unit plus 2 integration tests pass. A completed image build and real PDF compile remain an environment-dependent check.

## Prevention

Keep the worker under the opt-in `worker` Compose profile so normal development does not require a large TeX image pull. Cache the base images in CI or the deployment registry before running the worker smoke test.
