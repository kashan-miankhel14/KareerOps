FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore services/resume-compiler/KareerOps.ResumeCompiler.csproj \
    && dotnet publish services/resume-compiler/KareerOps.ResumeCompiler.csproj -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
RUN apt-get update \
    && apt-get install -y --no-install-recommends texlive-latex-base texlive-fonts-recommended poppler-utils \
    && rm -rf /var/lib/apt/lists/* \
    && useradd --create-home --uid 10001 kareerops \
    && mkdir -p /var/lib/kareerops/artifacts \
    && chown -R kareerops:kareerops /var/lib/kareerops
WORKDIR /app
COPY --from=build /out .
ENV RESUME_ARTIFACT_ROOT=/var/lib/kareerops/artifacts
VOLUME ["/var/lib/kareerops/artifacts"]
USER 10001
ENTRYPOINT ["dotnet", "KareerOps.ResumeCompiler.dll"]
