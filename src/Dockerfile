# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER root

# Install fontconfig for PDF generation (QuestPDF)
RUN apt-get update && \
    apt-get install -y fontconfig fonts-liberation && \
    rm -rf /var/lib/apt/lists/*

USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Ensure the .db folder is marked as a volume for database persistence
RUN mkdir -p /app/.db && chown -R $APP_UID:$APP_UID /app/.db
VOLUME ["/app/.db"]

RUN mkdir -p /app/keys && chmod -R 700 /app/keys
RUN chown -R $APP_UID:$APP_UID /app/keys

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

# Install LibMan CLI globally
RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli

# Add .NET tools to PATH
ENV PATH="$PATH:/root/.dotnet/tools"

WORKDIR /src

# Copy project file and restore dependencies
COPY ["AgencyCardPro.csproj", "./"]
RUN dotnet restore "AgencyCardPro.csproj"

# Restore LibMan dependencies
COPY ["libman.json", "./"]
RUN libman restore

# Copy the wwwroot folder to ensure static files are in place
COPY ["wwwroot/", "/app/wwwroot/"]
RUN chmod -R 755 /app/wwwroot

# Copy the rest of the application
COPY . .

# Build and publish the application
RUN dotnet publish "AgencyCardPro.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Install curl for healthcheck
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

# Expose port (HTTP only)
EXPOSE 8080

# Copy published application from build stage
COPY --from=build /app/publish .
# Copy wwwroot with libman dependencies
COPY --from=build /app/wwwroot ./wwwroot

# For SQLite: Create directories for database file and data protection keys
RUN mkdir -p /app/data /app/keys && chmod -R 700 /app/keys
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/agencycardpro.db"

# Set ASP.NET Core environment
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_HTTP_PORTS=8080

ENTRYPOINT ["dotnet", "AgencyCardPro.dll"]
