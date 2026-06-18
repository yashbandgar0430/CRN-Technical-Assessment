# CRN Technical Assessment - Product API

## Overview

This project is a RESTful Web API developed using .NET 8 and ASP.NET Core for managing Products and Items. The application follows a layered architecture with Repository Pattern and Service Layer to keep the code modular, maintainable, and easy to test.

The API supports complete CRUD operations, JWT-based authentication, Entity Framework Core with SQL Server, Swagger documentation, Docker support, and unit testing using xUnit and Moq.

---

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger / OpenAPI
- xUnit
- Moq
- Docker
- C#

---

## Project Structure

```
CRN.TechnicalAssessment
?
??? CRN.Product.API
?   ??? Controllers
?   ??? Middleware
?   ??? Program.cs
?   ??? appsettings.json
?
??? CRN.Product.Application
?   ??? DTOs
?   ??? Interfaces
?   ??? Services
?   ??? Validators
?
??? CRN.Product.Domain
?   ??? Entities
?
??? CRN.Product.Infrastructure
?   ??? Data
?   ??? Repositories
?   ??? Identity
?
??? CRN.Product.Application.Tests
```

---

## Architecture

The request flow follows a clean layered approach.

```
Client
   ?
   ?
ProductsController
   ?
   ?
IProductService
   ?
   ?
ProductService
   ?
   ?
IProductRepository
   ?
   ?
ProductRepository
   ?
   ?
ApplicationDbContext
   ?
   ?
SQL Server
```

---

## Authentication Flow

```
Client
   ?
   ?
POST /api/Auth/login
   ?
   ?
AuthController
   ?
   ?
TokenService
   ?
   ?
Generate JWT Access Token
Generate Refresh Token
   ?
   ?
Return Tokens
   ?
   ?
Use Bearer Token to Access Protected APIs
```

---

## Features

- JWT Authentication
- Refresh Token Generation
- Product CRUD APIs
- Entity Framework Core
- SQL Server Integration
- Repository Pattern
- Service Layer
- Swagger Documentation
- Docker Support
- Structured Logging
- Custom Exception Middleware
- Unit Testing with xUnit and Moq

---

## Database

The application uses SQL Server with Entity Framework Core migrations.

Tables:

- Products
- Items

Relationship:

```
Product (1)
    ?
    ?
    ?
Item (Many)
```

---

## Running the Project

### 1. Clone Repository

```bash
git clone <repository-url>
```

### 2. Restore Packages

```bash
dotnet restore
```

### 3. Apply Migrations

```bash
Update-Database
```

### 4. Run Application

```bash
dotnet run
```

or run using Visual Studio.

---

## Swagger

Swagger UI is available after running the application.

Example:

```
https://localhost:<port>/swagger
```

---

## Authentication

Login Endpoint:

```
POST /api/Auth/login
```

Sample Request:

```json
{
  "username": "admin",
  "password": "password"
}
```

The API returns:

- Access Token
- Refresh Token
- Expiration Time

Use the generated access token in Swagger Authorize:

```
Bearer <access_token>
```

---

## Available Endpoints

### Products

| Method | Endpoint |
|---------|----------|
| GET | /api/Products |
| GET | /api/Products/{id} |
| POST | /api/Products |
| PUT | /api/Products |
| DELETE | /api/Products/{id} |

### Authentication

| Method | Endpoint |
|---------|----------|
| POST | /api/Auth/login |

---

## Unit Testing

The solution includes unit testing using:

- xUnit
- Moq

A sample service-layer test verifies `GetAllProductsAsync()` by mocking the repository and validating the returned data without connecting to the actual database.

---

## Design Decisions

- Layered Architecture
- Dependency Injection
- Repository Pattern
- Service Layer
- DTO-based communication
- Asynchronous programming using async/await
- JWT-based authentication
- Separation of concerns for better maintainability

---

## Future Improvements

- Persistent Refresh Token Storage
- Role-Based Authorization
- Integration Tests
- Pagination and Filtering
- CI/CD Pipeline

---

## Author

Developed as part of the CRN Technical Assessment using .NET 8 and modern backend development practices.

## Notes

This project was developed by following a layered architecture approach and focuses on clean code practices, 
separation of concerns, and maintainability. The implementation includes authentication,repository and service layers,
Swagger documentation, and unit testing to demonstrate 
common backend development practices in ASP.NET Core.