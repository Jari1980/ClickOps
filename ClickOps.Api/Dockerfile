# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy solution and project files
COPY ClickOps.slnx ./
COPY ClickOps.Api/ClickOps.Api.csproj ClickOps.Api/
COPY ClickOps.Contracts/ClickOps.Contracts.csproj ClickOps.Contracts/
COPY ClickOps.Worker/ClickOps.Worker.csproj ClickOps.Worker/

# Copy source code
COPY . .

# Restore dependencies inside Linux container
RUN dotnet restore ClickOps.Api/ClickOps.Api.csproj

# Publish application
RUN dotnet publish ClickOps.Api/ClickOps.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "ClickOps.Api.dll"]