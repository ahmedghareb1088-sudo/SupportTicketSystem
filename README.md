# Support Ticket System

A full-stack **support ticket management system** built with **ASP.NET Core 9** and **Angular**. The application provides a secure, role-based platform for managing customer support requests from creation through assignment, communication, activity tracking, and time tracking.

---

## Overview

The Support Ticket System is designed around three user roles:

- **Customer**
- **Support Agent**
- **Administrator**

The platform provides a complete support-ticket workflow with:

- Secure authentication and authorization
- Role-based access control
- Ticket creation and management
- Ticket assignment and unassignment
- Ticket status and priority management
- Customer and support-agent ticket visibility
- Ticket comments
- Ticket activity tracking
- Support-agent time tracking
- User administration
- Dashboard statistics and workload information
- RESTful APIs
- Automated unit and integration testing

---

## Technology Stack

### Backend

- **.NET 9**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server / SQL Server LocalDB**
- **JWT Authentication**
- **Refresh Tokens**
- **RESTful APIs**
- **Swagger / OpenAPI**
- **Clean Architecture**
- **Repository Pattern**
- **Dependency Injection**
- **xUnit**
- **Integration Testing**

### Frontend

- **Angular**
- **Angular Material**
- **TypeScript**
- **RxJS**
- **Responsive UI**
- **Lazy-loaded routes**
- **Route Guards**

---

## Architecture

The backend follows a **Clean Architecture** structure that separates domain logic, application concerns, infrastructure, and API delivery.

```text
src/
├── SupportTicket.Domain/
│   ├── Entities/
│   ├── Enums/
│   └── Common/
│
├── SupportTicket.Application/
│   ├── Abstractions/
│   ├── DTOs/
│   ├── Services/
│   └── Exceptions/
│
├── SupportTicket.Infrastructure/
│   ├── Persistence/
│   ├── Repositories/
│   ├── Configurations/
│   ├── Identity/
│   └── Migrations/
│
└── SupportTicket.API/
    ├── Controllers/
    ├── Middleware/
    └── Extensions/
```

The Angular frontend is located at:

```text
client/support-ticket-ui
```

### Architectural Approach

The solution uses:

- Clean Architecture
- Separation of concerns
- Dependency Injection
- Repository abstractions
- DTO-based application contracts
- Application services
- Domain entities and enums
- Dedicated infrastructure and persistence components
- API controllers and middleware
- Automated testing across multiple layers

---

# Main Features

## Authentication & Authorization

The authentication subsystem provides:

- User registration
- User login
- JWT access tokens
- Refresh tokens
- Role-based authorization
- Protected API endpoints
- Angular authentication handling
- Angular route guards

Authorization is enforced according to the user's role and the operation being performed.

---

## Ticket Management

Users can interact with tickets according to their permissions.

Supported ticket operations include:

- Create tickets
- View tickets
- Search tickets
- Filter tickets
- Change ticket status
- Change ticket priority
- Assign tickets to support agents
- Unassign tickets
- View customer-specific tickets
- Filter tickets assigned to support agents

The system applies role-based visibility to ensure that users only access tickets permitted by their role.

---

## Communication

Tickets support ongoing communication between users and support staff through:

- Ticket comments
- Ticket activity tracking
- Ticket activity timeline

The activity timeline provides a history of important ticket-related actions.

---

## Time Tracking

Support agents and administrators can record work performed on tickets.

Time-tracking functionality includes:

- Adding time entries
- Recording work duration
- Tracking time spent on individual tickets
- Viewing the total time spent on a ticket

---

## Administration

Administrators have additional system-management capabilities, including:

- Viewing users
- Activating users
- Deactivating users
- Changing user roles
- Assigning tickets to support agents

Administrative operations are protected by role-based authorization.

---

## Dashboard

The dashboard provides operational information about the support system, including:

- Ticket statistics
- Support-agent workload information

This provides administrators and authorized users with a high-level view of ticket activity and workload.

---

# Role Permissions

| Feature | Customer | Support Agent | Administrator |
|---|:---:|:---:|:---:|
| View own tickets | ✓ | ✓ | ✓ |
| Create tickets | ✓ | ✓ | ✓ |
| View assigned tickets | — | ✓ | ✓ |
| Add comments | ✓ | ✓ | ✓ |
| Track time | — | ✓ | ✓ |
| Assign tickets | — | — | ✓ |
| Manage users | — | — | ✓ |
| Change user roles | — | — | ✓ |
| Activate/deactivate users | — | — | ✓ |

> **Note:** Access to ticket and administrative operations is enforced according to the application's authorization rules.

---

# Database

The project uses **Entity Framework Core** with **SQL Server**.

## Development Database

The default development configuration uses SQL Server LocalDB:

```text
(localdb)\MSSQLLocalDB
```

Database name:

```text
SupportTicketSystemDb
```

## Entity Framework Core Migrations

EF Core migrations are included in:

```text
src/SupportTicket.Infrastructure/Migrations
```

The migrations provide the database schema history required to create and evolve the application's database.

---

# Getting Started

## Prerequisites

Install the following before running the application:

- [.NET 9 SDK](https://dotnet.microsoft.com/)
- [Node.js and npm](https://nodejs.org/)
- Angular CLI
- SQL Server or SQL Server LocalDB
- Git

---

# Running the Backend

From the repository root:

```bash
dotnet restore
dotnet build
dotnet run --project src/SupportTicket.API
```

The API will start using the application's configured ASP.NET Core environment.

## Swagger / OpenAPI

When running in the development environment, Swagger/OpenAPI is available through the application's configured Swagger endpoint.

Swagger provides interactive API documentation and allows developers to:

- Explore available endpoints
- Review request and response contracts
- Authenticate against protected endpoints
- Test API operations

---

# Running the Frontend

Navigate to the Angular application:

```bash
cd client/support-ticket-ui
```

Install the frontend dependencies:

```bash
npm install
```

Start the Angular development server:

```bash
ng serve
```

The frontend is available at:

```text
http://localhost:4200
```

---

# Testing

Run the complete .NET test suite from the repository root:

```bash
dotnet test
```

The project includes automated tests covering:

- Domain unit tests
- Application service unit tests
- API integration tests
- Infrastructure integration tests

The test suite is intended to validate both application behavior and integration between the major system components.

---

# Build

## Backend

From the repository root:

```bash
dotnet build
```

## Frontend

```bash
cd client/support-ticket-ui
ng build
```

---

# Security

Security is an important part of the application architecture.

The system uses:

- JWT-based authentication
- Refresh-token authentication
- Role-based authorization
- Protected API endpoints
- Server-side authorization
- Angular route guards
- Environment-specific configuration

## Secrets and Credentials

Development secrets and credentials should **never be committed to source control**.

The repository uses placeholder configuration values for development secrets. Production credentials and sensitive configuration should be supplied through an appropriate secure configuration mechanism, such as:

- Environment-specific configuration
- Environment variables
- User Secrets for local development
- A secure secrets-management solution

---

# Project Structure

The repository is organized into backend and frontend components:

```text
SupportTicketSystem/
│
├── src/
│   ├── SupportTicket.Domain/
│   ├── SupportTicket.Application/
│   ├── SupportTicket.Infrastructure/
│   └── SupportTicket.API/
│
├── client/
│   └── support-ticket-ui/
│
└── tests/
    └── ...
```

### Backend Responsibilities

**SupportTicket.Domain**

Contains the core domain model, including entities, enums, and common domain components.

**SupportTicket.Application**

Contains application-level contracts and business services, including abstractions, DTOs, services, and application exceptions.

**SupportTicket.Infrastructure**

Contains persistence, repositories, Entity Framework Core configuration, identity-related infrastructure, and database migrations.

**SupportTicket.API**

Contains the HTTP API layer, including controllers, middleware, and API extensions.

### Frontend

**client/support-ticket-ui**

Contains the Angular application, including the user interface, authentication handling, route guards, services, and feature modules/routes.

---

# Development Workflow

A typical development workflow is:

```text
User
  │
  ▼
Angular Frontend
  │
  ▼
ASP.NET Core Web API
  │
  ├── Authentication / Authorization
  │
  ├── Application Services
  │
  ├── Domain Logic
  │
  └── Infrastructure / Repositories
          │
          ▼
      SQL Server
```

This separation allows the application to maintain clear boundaries between presentation, application logic, domain logic, and infrastructure concerns.

# Screenshots

The following screenshots demonstrate the main application workflows and administrative capabilities.

## Authentication

![Login](docs/screenshots/01-login.png)

## Administrator Dashboard

![Administrator Dashboard - Overview](docs/screenshots/02.1-admin-dashboard.png)

![Administrator Dashboard - Detailed View](docs/screenshots/02.2-admin-dashboard.png)

## Ticket Management

![Customer Ticket List](docs/screenshots/03-customer-tickets.png)

![Ticket Details - Overview](docs/screenshots/04.1-ticket-details.png)

![Ticket Details - Assignment and Activity](docs/screenshots/04.2-ticket-details.png)

## User Management

![User Management](docs/screenshots/05-user-management.png)

## Customer Ticket View

![Customer Tickets](docs/screenshots/06-Customer-Tickets.png)

## API Documentation

The REST API is documented using Swagger/OpenAPI.

![Swagger API Documentation](docs/screenshots/07.1-swagger.png)

![Swagger Authentication](docs/screenshots/07.2-swagger.png)

![Swagger Ticket Endpoints](docs/screenshots/07.3-swagger.png)

![Swagger API Operations](docs/screenshots/07.4-swagger.png)


# Project Status

The current implementation includes the complete core support-ticket workflow, including:

- Authentication
- Authorization
- Role-based access control
- User registration and login
- JWT access tokens
- Refresh tokens
- Ticket creation and management
- Ticket status management
- Ticket priority management
- Ticket assignment and unassignment
- Customer-specific ticket visibility
- Support-agent assignment filtering
- Comments
- Ticket activity tracking
- Time tracking
- User administration
- Role management
- User activation/deactivation
- Dashboard statistics
- Support-agent workload information
- Entity Framework Core database migrations
- Angular frontend
- Swagger/OpenAPI
- Automated unit tests
- Automated integration tests

The project demonstrates a production-oriented approach to building a full-stack support-ticket platform using **ASP.NET Core 9, Entity Framework Core, SQL Server, Angular, JWT authentication, Clean Architecture, RESTful APIs, and automated testing**.

---

# License

This project was developed as a **technical assessment and project demonstration**.
