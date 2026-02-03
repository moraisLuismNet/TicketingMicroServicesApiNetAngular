# Dockerfile for the UsersMicroService application

# Compilation stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all project files
COPY ["UsersMicroService.Api/UsersMicroService.Api.csproj", "UsersMicroService.Api/"]
COPY ["UsersMicroService.Application/UsersMicroService.Application.csproj", "UsersMicroService.Application/"]
COPY ["UsersMicroService.Domain/UsersMicroService.Domain.csproj", "UsersMicroService.Domain/"]
COPY ["UsersMicroService.Infrastructure/UsersMicroService.Infrastructure.csproj", "UsersMicroService.Infrastructure/"]

# Restore main project
RUN dotnet restore "UsersMicroService.Api/UsersMicroService.Api.csproj"

# Copy the rest of the code
COPY . .

# Build the project
WORKDIR "/src/UsersMicroService.Api"
RUN dotnet build "UsersMicroService.Api.csproj" -c Release -o /app/build

# Publication stage
FROM build AS publish
RUN dotnet publish "UsersMicroService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UsersMicroService.Api.dll"]
