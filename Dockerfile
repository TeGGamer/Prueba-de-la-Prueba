# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files first for better caching
COPY TalentoPlus.sln ./
COPY TalentoPlus.Domain/TalentoPlus.Domain.csproj TalentoPlus.Domain/
COPY TalentoPlus.Application/TalentoPlus.Application.csproj TalentoPlus.Application/
COPY TalentoPlus.Infrastructure/TalentoPlus.Infrastructure.csproj TalentoPlus.Infrastructure/
COPY TalentoPlus.API/TalentoPlus.API.csproj TalentoPlus.API/

# Restore dependencies
RUN dotnet restore TalentoPlus.API/TalentoPlus.API.csproj

# Copy all source code
COPY . .

# Build the application
WORKDIR /src/TalentoPlus.API
RUN dotnet build -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage - using Alpine for smaller image size
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime
WORKDIR /app

# Install ICU for globalization support (needed for some .NET features)
RUN apk add --no-cache icu-libs
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# Copy published app
COPY --from=publish /app/publish .

# Create non-root user for security
RUN adduser -D appuser
USER appuser

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD wget --no-verbose --tries=1 --spider http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "TalentoPlus.API.dll"]
