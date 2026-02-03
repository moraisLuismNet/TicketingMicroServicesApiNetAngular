# Ticketing Microservices (Api .NET & Angular)

A comprehensive, full-stack Ticketing System built with a **Microservices Architecture** using **.NET 8** and **Angular 20**. This project demonstrates a production-ready distributed system featuring Clean Architecture principles within each service, containerization, and automated notifications.

---

## 🏗️ Architecture

The system is composed of four independent microservices and a modern frontend, orchestrated with Docker:

- **Users MicroService (Port 5007)**: Manages profiles, roles, and JWT authentication.
- **Tickets MicroService (Port 5012)**: Core logic for tickets, attachments, and inter-service coordination.
- **Notifications MicroService (Port 5278)**: Handles email alerts via Brevo API.
- **AuditLogs MicroService (Port 5001)**: Comprehensive activity tracking.
- **Ticketing Angular (Port 4200)**: Unified frontend for all services.

---

## � Key Features

- **Microservices Architecture**: Loose coupling and independent scalability.
- **Role-Based Access**: Specialized views for Admins, Agents, and Customers.
- **Real-time Tracking**: Monitor ticket status and priority changes.
- **Cloud Storage**: Integrated with **Cloudinary** for ticket attachments.
- **Email Notifications**: Automated alerts for status updates via **Brevo**.
- **Audit Logging**: Every action recorded for security and traceability.
- **Dockerized**: Entire stack ready with a single command.

---

## 🛠️ Technology Stack

- **Backend**: .NET 8 (C#) & Entity Framework Core
- **Database**: SQL Server 2022
- **Frontend**: Angular 20 & TypeScript 5.8
- **External APIs**: Cloudinary (Storage) & Brevo (Email)
- **Containerization**: Docker & Docker Compose

---

## 📂 Project Structure

```text
TicketingMicroServicesApiNetAngular/
├── TicketingMicroServicesApiNet/     # 4 .NET Microservices
│   ├── AuditLogsMicroService/
│   ├── NotificationsMicroService/
│   ├── TicketsMicroService/
│   └── UsersMicroService/
├── TicketingMicroServicesAngular/    # Angular 20 Frontend
├── docker-compose.yml                # Main orchestration file
└── .env                              # Environment variables (Brevo & Cloudinary)
```

---

## ⚙️ Getting Started

### Prerequisites
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Quick Start (Docker)
The entire stack is configured to run in Docker. This includes the database, all 4 microservices, and the frontend.

#### 1. Configure Environment
Create a `.env` file in the root directory with your credentials:
```env
BREVO_API_KEY=your_brevo_api_key
CLOUDINARY_CLOUD_NAME=your_cloud_name
CLOUDINARY_API_KEY=your_api_key
CLOUDINARY_API_SECRET=your_api_secret
```

#### 2. Run the System
Start the containers using Docker Compose:
```bash
docker-compose up -d --build
```
*Wait a few seconds for SQL Server to initialize and migrations to run automatically.*

#### 3. Access
- **Frontend**: [http://localhost:4200](http://localhost:4200)
- **Services (Swagger)**:
  - Users: [http://localhost:5007/swagger](http://localhost:5007/swagger)
  - Tickets: [http://localhost:5012/swagger](http://localhost:5012/swagger)
  - Notifications: [http://localhost:5278/swagger](http://localhost:5278/swagger)
  - AuditLogs: [http://localhost:5001/swagger](http://localhost:5001/swagger)

---

## 🔐 Default Credentials (Seeded)

| Role | Username | Password |
| :--- | :--- | :--- |
| **Admin** | `luism.desarrollo` | `123456` |
| **Agent** | `LuismDev` | `123456` |
| **Customer** | `LuisM` | `12345678` |

---

## 📸 Screenshots

### Backend
<kbd>
  <img src="TicketingMicroServicesApiNet/img/AuditLogsMicroService.png" width="80%" alt="AuditLogsMicroService">
</kbd>
<kbd>
  <img src="TicketingMicroServicesApiNet/img/NotificationsMicroService.png" width="80%" alt="NotificationsMicroService">
</kbd>
<kbd>
  <img src="TicketingMicroServicesApiNet/img/TicketsMicroService.png" width="80%" alt="TicketsMicroService">
</kbd>
<kbd>
  <img src="TicketingMicroServicesApiNet/img/UsersMicroService.png" width="80%" alt="UsersMicroService">
</kbd>

### Frontend 
| | | |
| :---: | :---: | :---: |
| <kbd><img src="TicketingMicroServicesAngular/img/01.png" width="40%" height="90%" alt="TicketingAngular_01"></kbd> | <kbd><img src="TicketingMicroServicesAngular/img/02.png" width="40%" height="90%" alt="TicketingAngular_02"></kbd> | <kbd><img src="TicketingMicroServicesAngular/img/03.png" width="90%" height="90%" alt="TicketingAngular_03"></kbd> |
| <kbd><img src="TicketingMicroServicesAngular/img/04.png" width="90%" height="90%" alt="TicketingAngular_04"></kbd> | <kbd><img src="TicketingMicroServicesAngular/img/05.png" width="110%" height="90%" alt="TicketingAngular_05"></kbd> | <kbd><img src="TicketingMicroServicesAngular/img/06.png" width="110%" height="90%" alt="TicketingAngular_06"></kbd> |
| <kbd><img src="TicketingMicroServicesAngular/img/07.png" width="90%" height="90%" alt="TicketingAngular_07"></kbd> | <kbd><img src="TicketingMicroServicesAngular/img/08.png" width="90%" height="90%" alt="TicketingAngular_08"></kbd> | <kbd><img src="TicketingMicroServicesAngular/img/09.png" width="90%" height="90%" alt="TicketingAngular_09"></kbd> |
| <kbd><img src="TicketingMicroServicesAngular/img/10.png" width="90%" height="90%" alt="TicketingAngular_10"></kbd> 


---

## 🔗 Links

- [Backend Documentation](TicketingMicroServicesApiNet/README.md)
- [Frontend Documentation](TicketingMicroServicesAngular/README.md)
- [DeepWiki Project Page](https://deepwiki.com/moraisLuismNet/TicketingMicroServicesApiNetAngular)

---

Developed by [moraisLuismNet](https://github.com/moraisLuismNet)
