# Dockerfile for the TicketsMicroService application

# Compilation stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all project files
COPY ["TicketsMicroService.Api/TicketsMicroService.Api.csproj", "TicketsMicroService.Api/"]
COPY ["TicketsMicroService.Application/TicketsMicroService.Application.csproj", "TicketsMicroService.Application/"]
COPY ["TicketsMicroService.Domain/TicketsMicroService.Domain.csproj", "TicketsMicroService.Domain/"]
COPY ["TicketsMicroService.Infrastructure/TicketsMicroService.Infrastructure.csproj", "TicketsMicroService.Infrastructure/"]

# Restore main project
RUN dotnet restore "TicketsMicroService.Api/TicketsMicroService.Api.csproj"

# Copy the rest of the code
COPY . .

# Build the project
WORKDIR "/src/TicketsMicroService.Api"
RUN dotnet build "TicketsMicroService.Api.csproj" -c Release -o /app/build

# Publication stage
FROM build AS publish
RUN dotnet publish "TicketsMicroService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TicketsMicroService.Api.dll"]
