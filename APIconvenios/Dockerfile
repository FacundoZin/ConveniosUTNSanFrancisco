# ============================================================
# Stage 1: Build and publish
# ============================================================
FROM mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src

COPY ["APIconvenios.csproj", "./"]
RUN dotnet restore "APIconvenios.csproj"

COPY . .
RUN dotnet publish "APIconvenios.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ============================================================
# Stage 2: Runtime
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0-bookworm-slim AS final

RUN apt-get update && apt-get install -y --no-install-recommends \
    curl \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /app/publish .

RUN mkdir -p /app/data/documents /app/data/logs && chown -R $APP_UID:$APP_UID /app/data

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
ENV Storage__DataDir=/app/data

EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
    CMD sh -c 'curl -fsS "http://localhost:${PORT:-8080}/health" || exit 1'

USER $APP_UID

ENTRYPOINT ["dotnet", "APIconvenios.dll"]
