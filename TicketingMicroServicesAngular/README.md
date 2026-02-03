# TicketingMicroServicesAngular

Angular 20 frontend for the Microservices-based Ticketing system. This application provides a unified interface for interacting with the Users, Tickets, and AuditLogs services.

## Features

- **Authentication**: JWT-based login with role-based access control.
- **Tickets Management**: Full lifecycle management with attachments and comments.
- **Dashboard**: Advanced filtering and pagination for managing tickets.
- **Responsive Design**: Modern UI built with CSS and smooth micro-animations.

## Prerequisites

- Node.js 18+ and npm
- Angular CLI 20 (for local development)

## Installation

```bash
npm install
```

## Development Server

```bash
npm start
```

Navigate to `http://localhost:4200/`. The application will automatically reload if you change any of the source files.

## Build

```bash
npm run build
```

The build artifacts will be stored in the `dist/` directory.

## Default Credentials

Use these credentials to login (seeded in the `users-ms` database):

| Role | Username | Password |
| :--- | :--- | :--- |
| **Admin** | `luism.desarrollo` | `123456` |
| **Agent** | `LuismDev` | `123456` |
| **Customer** | `LuisM` | `12345678` |

## Project Structure

```
src/
├── app/
│   ├── core/              # Core services, models, guards, interceptors
│   ├── features/          # Feature modules (auth, tickets, dashboard, logs)
│   ├── shared/            # Shared components and layouts
│   └── app.config.ts      # Application configuration
├── environments/          # Environment configurations (Service URLs)
└── styles.css             # Global styles
```

## Technologies

- **Angular 20**: (Standalone Components & Signals)
- **TypeScript 5.8**
- **RxJS 7.8**
- **Modern CSS**: Using HSL palettes and glassmorphism.

## API Configuration (Local Dev)

Update the service URLs in `src/environments/environment.ts` if you are not using Docker:

```typescript
export const environment = {
  production: false,
  usersUrl: 'http://localhost:5007/api',
  ticketsUrl: 'http://localhost:5012/api',
  auditLogsUrl: 'http://localhost:5001/api'
};
```

---
## 📸 Screenshots

| | | |
| :---: | :---: | :---: |
| <kbd><img src="img/01.png" width="40%" height="90%" alt="TicketingAngular_01"></kbd> | <kbd><img src="img/02.png" width="40%" height="90%" alt="TicketingAngular_02"></kbd> | <kbd><img src="img/03.png" width="90%" height="90%" alt="TicketingAngular_03"></kbd> |
| <kbd><img src="img/04.png" width="90%" height="90%" alt="TicketingAngular_04"></kbd> | <kbd><img src="img/05.png" width="110%" height="90%" alt="TicketingAngular_05"></kbd> | <kbd><img src="img/06.png" width="110%" height="90%" alt="TicketingAngular_06"></kbd> |
| <kbd><img src="img/07.png" width="90%" height="90%" alt="TicketingAngular_07"></kbd> | <kbd><img src="img/08.png" width="90%" height="90%" alt="TicketingAngular_08"></kbd> | <kbd><img src="img/09.png" width="90%" height="90%" alt="TicketingAngular_09"></kbd> |
| <kbd><img src="img/10.png" width="90%" height="90%" alt="TicketingAngular_10"></kbd> 


[DeepWiki moraisLuismNet/TicketingMicroServicesAngular](https://deepwiki.com/moraisLuismNet/TicketingMicroServicesAngular)
