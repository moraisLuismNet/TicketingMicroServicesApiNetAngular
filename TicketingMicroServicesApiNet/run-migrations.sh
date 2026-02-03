#!/bin/bash

echo "UPDATING UsersMicroService database..."
dotnet ef database update --project UsersMicroService/UsersMicroService.Infrastructure/UsersMicroService.Infrastructure.csproj --startup-project UsersMicroService/UsersMicroService.Api/UsersMicroService.Api.csproj

echo "UPDATING TicketsMicroService database..."
dotnet ef database update --project TicketsMicroService/TicketsMicroService.Infrastructure/TicketsMicroService.Infrastructure.csproj --startup-project TicketsMicroService/TicketsMicroService.Api/TicketsMicroService.Api.csproj

echo "CREATING AND UPDATING AuditLogsMicroService database..."
dotnet ef migrations add InitialCreate --project AuditLogsMicroService/AuditLogsMicroService.Infrastructure/AuditLogsMicroService.Infrastructure.csproj --startup-project AuditLogsMicroService/AuditLogsMicroService.Api/AuditLogsMicroService.Api.csproj
dotnet ef database update --project AuditLogsMicroService/AuditLogsMicroService.Infrastructure/AuditLogsMicroService.Infrastructure.csproj --startup-project AuditLogsMicroService/AuditLogsMicroService.Api/AuditLogsMicroService.Api.csproj

echo "UPDATING NotificationsMicroService database..."
dotnet ef database update --project NotificationsMicroService/NotificationsMicroService.Infrastructure/NotificationsMicroService.Infrastructure.csproj --startup-project NotificationsMicroService/NotificationsMicroService.Api/NotificationsMicroService.Api.csproj

echo "All migrations finished SUCCESSFULY."
