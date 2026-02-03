# Dockerfile for the AuditLogsMicroService application

# Compilation stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all project files
COPY ["AuditLogsMicroService.Api/AuditLogsMicroService.Api.csproj", "AuditLogsMicroService.Api/"]
COPY ["AuditLogsMicroService.Application/AuditLogsMicroService.Application.csproj", "AuditLogsMicroService.Application/"]
COPY ["AuditLogsMicroService.Domain/AuditLogsMicroService.Domain.csproj", "AuditLogsMicroService.Domain/"]
COPY ["AuditLogsMicroService.Infrastructure/AuditLogsMicroService.Infrastructure.csproj", "AuditLogsMicroService.Infrastructure/"]

# Restore main project
RUN dotnet restore "AuditLogsMicroService.Api/AuditLogsMicroService.Api.csproj"

# Copy the rest of the code
COPY . .

# Build the project
WORKDIR "/src/AuditLogsMicroService.Api"
RUN dotnet build "AuditLogsMicroService.Api.csproj" -c Release -o /app/build

# Publication stage
FROM build AS publish
RUN dotnet publish "AuditLogsMicroService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AuditLogsMicroService.Api.dll"]
