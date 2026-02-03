# Dockerfile for the NotificationsMicroService application

# Compilation stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all project files
COPY ["NotificationsMicroService.Api/NotificationsMicroService.Api.csproj", "NotificationsMicroService.Api/"]
COPY ["NotificationsMicroService.Application/NotificationsMicroService.Application.csproj", "NotificationsMicroService.Application/"]
COPY ["NotificationsMicroService.Domain/NotificationsMicroService.Domain.csproj", "NotificationsMicroService.Domain/"]
COPY ["NotificationsMicroService.Infrastructure/NotificationsMicroService.Infrastructure.csproj", "NotificationsMicroService.Infrastructure/"]

# Restore main project
RUN dotnet restore "NotificationsMicroService.Api/NotificationsMicroService.Api.csproj"

# Copy the rest of the code
COPY . .

# Build the project
WORKDIR "/src/NotificationsMicroService.Api"
RUN dotnet build "NotificationsMicroService.Api.csproj" -c Release -o /app/build

# Publication stage
FROM build AS publish
RUN dotnet publish "NotificationsMicroService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NotificationsMicroService.Api.dll"]
