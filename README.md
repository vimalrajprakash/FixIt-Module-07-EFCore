# FixIt – Module 7: Entity Framework Core

## Project Name
FixIt – Service Hub

## Use Case
Service Catalogue Database Management

## Objective
Develop a database-driven REST API using ASP.NET Core, Entity Framework Core and SQL Server to manage service catalogue information permanently.

## Technologies Used
- C#
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- Microsoft SQL Server
- SQL Server Management Studio
- Swagger
- Git and GitHub

## Database Name
FixItModule7DB

## Service Entity

| Property | Data Type |
|---|---|
| Id | int |
| Name | string |
| Category | string |
| Description | string |
| Price | decimal |
| IsAvailable | bool |

## Concepts Implemented
- Object Relational Mapping (ORM)
- Code First Approach
- DbContext
- DbSet
- Dependency Injection
- Database Migrations
- Data Seeding
- LINQ Queries
- Asynchronous Programming
- CRUD Operations
- Persistent Database Storage

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/services | Retrieve all services |
| GET | /api/services/{id} | Retrieve service by ID |
| POST | /api/services | Create a service |
| PUT | /api/services/{id} | Update a service |
| DELETE | /api/services/{id} | Delete a service |
| GET | /api/services/available | Retrieve available services |

## Project Structure
- Models/Service.cs
- Data/ApplicationDbContext.cs
- Controllers/ServicesController.cs
- Migrations/
- Program.cs
- appsettings.json
- FixIt.Module7.csproj

## How to Run
1. Install the .NET 8 SDK and SQL Server.
2. Configure the SQL Server connection string in appsettings.json.
3. Execute `dotnet restore`.
4. Execute `dotnet build`.
5. Install the compatible EF Core command-line tool.
6. Execute `dotnet ef database update`.
7. Execute `dotnet run --urls http://localhost:5050`.
8. Open http://localhost:5050/swagger/index.html.
9. Test the CRUD endpoints.

## Features
- Automatic service ID generation.
- Permanent SQL Server storage.
- Service creation and retrieval.
- Service modification and deletion.
- Available service filtering.
- Price-based sorting.
- Input validation.
- Asynchronous database operations.

## Conclusion
This module demonstrates how Entity Framework Core can be integrated into the FixIt Service Hub backend to perform database operations using C# entities instead of manually writing SQL queries.

This educational assignment implements a simplified service catalogue. Authentication, authorization, provider-specific pricing and other production features are outside its scope.
