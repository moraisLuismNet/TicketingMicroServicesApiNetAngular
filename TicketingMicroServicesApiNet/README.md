# TicketingMicroServicesApiNet

A modern microservices-based ticketing system built with .NET 8, following best practices for distributed systems. This backend handles user management, ticket lifecycle, automated notifications, and comprehensive audit logging.

## 🏗 Architecture

The system is composed of four independent microservices, each with its own database to ensure loose coupling and scalability:

- **Users MicroService (Port 5007)**: Manages user profiles, roles, and authenticates requests using JWT.
- **Tickets MicroService (Port 5012)**: Handles the core ticketing logic, including creation, updates, and attachments. It integrates with Cloudinary for cloud storage.
- **Notifications MicroService (Port 5278)**: Responsible for sending email alerts using the Brevo API.
- **AuditLogs MicroService (Port 5001)**: Records all significant actions within the system for security and tracking purposes.

### Communication Pattern
The services communicate via **REST/HTTP** calls. For instance, the Tickets service fetches user data from the Users service and triggers email sends via the Notifications service.

## 🚀 Key Features

- **Microservices Architecture**: Distributed system design for better maintainability.
- **JWT Authentication**: Secure API access with token-based authorization.
- **Cloud Storage**: Integrated with **Cloudinary** for managing ticket attachments.
- **Email Notifications**: Automatic notifications via **Brevo** (formerly Sendinblue).
- **Audit Logging**: Comprehensive tracking of all state changes.
- **Modern .NET**: Built using .NET 8 and Entity Framework Core.

## 🛠 Tech Stack

- **Framework**: .NET 8 Web API
- **Persistence**: SQL Server with Entity Framework Core
- **Authentication**: JWT (JSON Web Token)
- **External Services**:
  - **Cloudinary**: File storage for ticket attachments.
  - **Brevo**: Transactional email service.
- **Testing/Documentation**: Swagger / OpenAPI

## 🏁 Getting Started

### Configuration

Each service looks for a `.env` file or environment variables for sensitive configuration. Key variables include:

- `JwtSettings__Secret`: Secret key for JWT signing.
- `CloudinarySettings__CloudName`: Your Cloudinary cloud name.
- `CloudinarySettings__ApiKey`: Your Cloudinary API key.
- `CloudinarySettings__ApiSecret`: Your Cloudinary API secret.
- `BrevoApiKey`: Your Brevo API key for sending emails.

### Database Initialization

Each service is configured to automatically apply its migrations upon startup. When you run the system for the first time via Docker, the databases will be created and seeded automatically.

### Running the Application

To start all microservices simultaneously, use the provided startup script:

```bash
./start-services.sh
```

This will launch all services and open their respective Swagger pages in your default browser.

## 📸 Screenshots

<kbd>
  <img src="img/AuditLogsMicroService.png" width="80%" alt="AuditLogsMicroService">
</kbd>
<kbd>
  <img src="img/NotificationsMicroService.png" width="80%" alt="NotificationsMicroService">
</kbd>
<kbd>
  <img src="img/TicketsMicroService.png" width="80%" alt="TicketsMicroService">
</kbd>
<kbd>
  <img src="img/UsersMicroService.png" width="80%" alt="UsersMicroService">
</kbd>


### Databases Relationship Diagram
| <kbd><img src="img/AuditLogsBD.png" width="30%" height="30%" alt="AuditLogsBD"></kbd> | <kbd><img src="img/NotificationsBD.png" width="30%" height="30%" alt="NotificationsBD"></kbd> | <kbd><img src="img/UsersBD.png" width="30%" height="30%" alt="UsersBD"></kbd>  | <kbd><img src="img/TicketsBD.png" width="60%" height="60%" alt="TicketsBD"></kbd> |

---

[DeepWiki moraisLuismNet/TicketingMicroServicesApiNet](https://deepwiki.com/moraisLuismNet/TicketingMicroServicesApiNet)