#!/bin/bash

# Start all microservices in parallel
echo "Starting all microservices..."

dotnet run --project AuditLogsMicroService/AuditLogsMicroService.Api/AuditLogsMicroService.Api.csproj &
dotnet run --project NotificationsMicroService/NotificationsMicroService.Api/NotificationsMicroService.Api.csproj &
dotnet run --project TicketsMicroService/TicketsMicroService.Api/TicketsMicroService.Api.csproj &
dotnet run --project UsersMicroService/UsersMicroService.Api/UsersMicroService.Api.csproj &

# Function to wait for a service to be ready
wait_for_service() {
    local url=$1
    local name=$2
    echo "Waiting for $name to start at $url..."
    # We poll every 5 seconds until curl succeeds
    while ! curl -s -f "$url" > /dev/null; do
        printf "."
        sleep 5
    done
    echo -e "\n[OK] $name is up and running!"
}

echo "Waiting for microservices to initialize (this may take a minute or two)..."

# Wait for each service sequentially (they are already running in parallel)
wait_for_service "http://localhost:5001/swagger/index.html" "AuditLogsMicroService"
wait_for_service "http://localhost:5278/swagger/index.html" "NotificationsMicroService"
wait_for_service "http://localhost:5012/swagger/index.html" "TicketsMicroService"
wait_for_service "http://localhost:5007/swagger/index.html" "UsersMicroService"

echo "Opening Swagger pages in browser..."
start http://localhost:5001/swagger
start http://localhost:5278/swagger
start http://localhost:5012/swagger
start http://localhost:5007/swagger

echo "All services are running. Press Ctrl+C in this terminal to stop (though background processes may persist)."
wait

echo "All services stopped."

