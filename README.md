# School Management System

A RESTful Web API built with **ASP.NET Core 8** using **Clean Architecture** principles. The project aims to provide a maintainable and scalable foundation for managing school-related data, with a focus on separation of concerns, reusable components, and organized backend development.

The project is currently under development, with the Student Management module being the first implemented feature.

## ✨ Current Features

### Student Management

- Retrieve all students.
- Retrieve a specific student by ID.
- Create a new student.
- Check for duplicate student names before creating a new record.
- Map incoming commands to domain entities using AutoMapper.

### API Design

- Organized and custom API routing.
- Centralized API response handling.
- Input validation using Data Annotations.
- Consistent response structure across endpoints.

## 🏗️ Architecture

The project follows **Clean Architecture** principles to maintain separation of concerns, improve maintainability, and reduce dependencies between application layers.

The solution is organized into five projects:

- **API Layer (`SchoolProject.Api`):** Handles HTTP requests, controllers, API endpoints, and application configuration. Acts as the entry point for client communication.

- **Core Layer (`SchoolProject.Core`):** Contains application features, CQRS commands and queries, handlers, validations, response handling, and mapping configurations. Responsible for coordinating application use cases.

- **Domain Layer (`SchoolProject.Domain`):** Contains core business entities, domain models, and application metadata that represent the fundamental concepts of the system.

- **Infrastructure Layer (`SchoolProject.Infrastructure`):** Handles database operations, Entity Framework Core configuration, migrations, repositories, and data access implementations.

- **Service Layer (`SchoolProject.Service`):** Contains service abstractions and implementations, providing reusable services and handling service-related operations.

## 🧩 Design Patterns & Concepts

The project applies several software engineering principles and design patterns:

- **Clean Architecture:** Separation of application responsibilities into independent layers.
- **CQRS:** Separating read operations (Queries) from write operations (Commands).
- **MediatR:** Mediates communication between controllers and request handlers.
- **Repository Pattern:** Abstracts database access logic.
- **Generic Repository Pattern:** Provides reusable data access operations.
- **Dependency Injection:** Manages dependencies between application components.

## 🛠️ Technologies & Tools

| Technology            | Purpose                        |
| --------------------- | ------------------------------ |
| C#                    | Main programming language      |
| .NET 8                | Backend framework              |
| ASP.NET Core Web API  | Building RESTful APIs          |
| Entity Framework Core | ORM and database operations    |
| SQL Server            | Relational database            |
| MediatR               | CQRS implementation            |
| AutoMapper            | Object-to-object mapping       |
| LINQ                  | Querying and data manipulation |
| Git & GitHub          | Version control                |

## 🗄️ Database

- SQL Server integration using Entity Framework Core.
- Code First approach.
- Database migrations.
- Entity relationships.
- Repository-based data access.

## 🚀 Getting Started

### Prerequisites

Make sure you have the following installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Visual Studio](https://visualstudio.microsoft.com/) or another compatible IDE.

### Installation

1. Clone the repository:
   ```
   git clone <repository-url>
   ```
2. Navigate to the project directory:
   ```
   cd SchoolProject
   ```
3. Configure your SQL Server connection string in `appsettings.json`.
4. Apply database migrations:
   ```
   dotnet ef database update
   ```
5. Run the application:
   ```
   dotnet run
   ```
6. Explore the available API endpoints through Swagger (if enabled).

## 📌 Project Status

<ins>In Progress</ins>

The project is actively being developed. The current implementation focuses on the Student Management module and establishing the core architecture.

Planned improvements include:

- Update and Delete Student operations.
- Expanding the application with additional school management modules.
- Enhanced validation and exception handling.
- Authentication and Authorization.
- Unit and Integration Testing.
- Pagination, Filtering, and Searching.

## 👨‍💻 Author

**Mahmoud Nasr**

Computer Science and Artificial Intelligence Graduate | .NET Backend Developer
