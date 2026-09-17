FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props global.json KareerOps.sln ./
COPY .config/ .config/
COPY services/core-api/KareerOps.CoreApi.csproj services/core-api/
RUN dotnet restore services/core-api/KareerOps.CoreApi.csproj
RUN dotnet tool restore

COPY services/core-api/ services/core-api/
RUN dotnet publish services/core-api/KareerOps.CoreApi.csproj --configuration Release --no-restore --output /app/publish

FROM build AS migration
ENTRYPOINT ["dotnet", "tool", "run", "dotnet-ef", "database", "update", "--project", "services/core-api/KareerOps.CoreApi.csproj", "--startup-project", "services/core-api/KareerOps.CoreApi.csproj"]

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
COPY --from=build /src/services/core-api/Resumes/Templates/ ./Resumes/Templates/
ENTRYPOINT ["dotnet", "KareerOps.CoreApi.dll"]
