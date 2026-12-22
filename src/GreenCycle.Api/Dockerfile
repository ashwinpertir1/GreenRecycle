# Stage 1: Restore and publish using the .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files first so Docker caches dotnet restore across code edits
COPY GreenCycle.sln ./
COPY src/GreenCycle.Api/GreenCycle.Api.csproj src/GreenCycle.Api/
COPY src/GreenCycle.Application/GreenCycle.Application.csproj src/GreenCycle.Application/
COPY src/GreenCycle.Domain/GreenCycle.Domain.csproj src/GreenCycle.Domain/
COPY src/GreenCycle.Infrastructure/GreenCycle.Infrastructure.csproj src/GreenCycle.Infrastructure/
COPY src/GreenCycle.ML/GreenCycle.ML.csproj src/GreenCycle.ML/
RUN dotnet restore src/GreenCycle.Api/GreenCycle.Api.csproj

# Copy the rest of the repository (respecting .dockerignore) and publish Release output
COPY . .
RUN dotnet publish src/GreenCycle.Api/GreenCycle.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Stage 2: ASP.NET runtime image with curl, running as non-root ($APP_UID)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Install curl for Compose healthchecks before dropping privileges
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

# Match the port expected by docker-compose.yml and Issue #2's test command
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./

# Required by Issue #2: non-root execution (prints 'app' for whoami in .NET container images)
USER $APP_UID
ENTRYPOINT ["dotnet", "GreenCycle.Api.dll"]