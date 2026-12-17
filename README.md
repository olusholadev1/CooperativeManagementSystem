# Cooperative Management System API

A RESTful backend API built with C# and ASP.NET Core for managing cooperative society operations, including members, loan applications, loan approvals, and repayments.

## Project Overview

The Cooperative Management System API is designed to support the core operations of a cooperative society through secure and structured backend services.

The project demonstrates practical backend engineering concepts, database management, authentication, authorization, and API development.

## Technologies Used

- C#
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- JWT Authentication
- Swagger / OpenAPI
- Postman
- Git and GitHub

## Implemented Features

### Authentication and Security
- User registration and login.
- Password hashing.
- JWT-based authentication.
- Role-based authorization.
- Claims-based authorization.
- Policy-based authorization.

### Member Management
- Member records management.
- Protected member endpoints.
- Retrieving member information.

### Loan Management
- Loan application management.
- Loan approval and rejection.
- Loan status management.
- Loan calculation service.
- Audit logging.

### Repayment Management
- Loan repayment functionality.
- Idempotency key implementation to help prevent duplicate operations.

### Database Management
- Entity Framework Core integration.
- SQL Server database integration.
- Database migrations.
- Entity relationships.
- RowVersion-based optimistic concurrency control.

### Exception Handling
- Centralized exception handling middleware.
- Consistent API error handling.

## Development Environment

- Visual Studio 2026
- .NET 11
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Postman

## Getting Started

### Prerequisites

Install:

- .NET 11 SDK
- Microsoft SQL Server
- Visual Studio or another compatible .NET IDE

### Installation

Clone the repository:

```bash
git clone https://github.com/Olusholadev1/CooperativeManagementSystem.git
```

Navigate to the API project directory:

```bash
cd CooperativeManagementSystem/CooperativeManagementSystem.API
```

Restore dependencies:

```bash
dotnet restore
```

Configure your SQL Server connection string in `appsettings.json`.

Apply database migrations:

```bash
dotnet ef database update
```

Run the application:

```bash
dotnet run
```

Open the Swagger URL displayed in your terminal to explore and test the API endpoints.

## Testing

The API can be tested using:

- Swagger UI
- Postman

Protected endpoints require a valid JWT access token and the appropriate authorization permissions.

## Future Improvements

- Custom authorization requirements and handlers.
- Resource-based authorization.
- Unit and integration testing.
- Refresh token implementation.
- Additional security improvements.
- Deployment and production-readiness improvements.

## Developer

**Olushola Olaiya**

Junior C#/.NET Backend Developer

GitHub: https://github.com/Olusholadev1

## Project Status

Actively under development.

---

Built with C#, ASP.NET Core, Entity Framework Core, and Microsoft SQL Server.
