# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER root
# Install Chrome dependencies and Chrome itself
RUN apt-get update && \
    apt-get install -y wget gnupg2 apt-transport-https ca-certificates && \
    apt-get install -y fonts-liberation libasound2 libatk-bridge2.0-0 libatk1.0-0 && \
    apt-get install -y libatspi2.0-0 libcups2 libdbus-1-3 libdrm2 libgbm1 && \
    apt-get install -y libgtk-3-0 libnspr4 libnss3 libx11-6 libxcb1 && \
    apt-get install -y libxcomposite1 libxdamage1 libxext6 libxfixes3 libxrandr2 && \
    apt-get install -y xdg-utils libu2f-udev libvulkan1 chromium && \
    rm -rf /var/lib/apt/lists/*

# Create directory for Chrome user data
RUN mkdir -p /chrome-user-data && \
    chmod 777 /chrome-user-data

ENV PUPPETEER_EXECUTABLE_PATH=/usr/bin/chromium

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
