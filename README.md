# School Management System

A RESTful Web API built with **ASP.NET Core 8** using **Clean Architecture** principles. The project aims to provide a maintainable and scalable foundation for managing school-related data, with a focus on separation of concerns, reusable components, and organized backend development.

The project is currently under development, with the Student Management module being the first implemented feature.

## ✨ Current Features

### Student Management

- Retrieve all students.
- Retrieve a specific student by ID.
- Create a new student.
- Update an existing student.
- Delete a student.
- Check for duplicate student names before creating a new record.
- Map incoming commands to domain entities using AutoMapper.
- Validate student data, including Arabic and English names.

### Pagination, Search & Ordering

- Implemented a reusable Generic Pagination mechanism.
- Applied pagination to the Student Management module.
- Added search functionality to filter student records.
- Added dynamic ordering using Enums.
- Included metadata in list and paginated responses.

### API Design & Response Handling

- Organized and custom API routing.
- Centralized API response handling using a custom response structure.
- Consistent response format across endpoints.
- Global exception handling using custom middleware.
- Input validation using Data Annotations and FluentValidation.
- Localization support in ASP.NET Core Web API.

## 🏗️ Architecture

The project follows **Clean Architecture** principles to maintain separation of concerns, improve maintainability, and reduce dependencies between application layers.

The solution is organized into five projects:

- **API Layer (`SchoolProject.Api`):** Handles HTTP requests, controllers, API endpoints, middleware, and application configuration. Acts as the entry point for client communication.

- **Core Layer (`SchoolProject.Core`):** Contains application features, CQRS commands and queries, handlers, validations, response handling, pagination logic, and mapping configurations. Responsible for coordinating application use cases.

- **Domain Layer (`SchoolProject.Domain`):** Contains core business entities, domain models, and application metadata that represent the fundamental concepts of the system.

- **Infrastructure Layer (`SchoolProject.Infrastructure`):** Handles database operations, Entity Framework Core configuration, migrations, entity configurations, repositories, and data access implementations.

- **Service Layer (`SchoolProject.Service`):** Contains service abstractions and implementations, providing reusable services and handling business-related operations.

## 🧩 Design Patterns & Concepts

The project applies several software engineering principles and design patterns:

- **Clean Architecture:** Separation of application responsibilities into independent layers.
- **CQRS:** Separating read operations (Queries) from write operations (Commands).
- **MediatR:** Mediates communication between controllers and request handlers.
- **Repository Pattern:** Abstracts database access logic.
- **Generic Repository Pattern:** Provides reusable data access operations.
- **Dependency Injection:** Manages dependencies between application components.
- **Generic Pagination:** Provides reusable pagination functionality across application features.

## 🛠️ Technologies & Tools

| Technology | Purpose |
| ---------- | ------- |
| C# | Main programming language |
| .NET 8 | Backend framework |
| ASP.NET Core Web API | Building RESTful APIs |
| Entity Framework Core | ORM and database operations |
| SQL Server | Relational database |
| MediatR | CQRS implementation |
| AutoMapper | Object-to-object mapping |
| FluentValidation | Application input validation |
| Data Annotations | Entity and model validation/configuration |
| Fluent API | Entity and database configuration |
| LINQ | Querying and data manipulation |
| Git & GitHub | Version control |

## 🗄️ Database

- SQL Server integration using Entity Framework Core.
- Code First approach.
- Database migrations.
- Entity relationships.
- Entity configurations using Data Annotations.
- Entity configurations using Fluent API.
- Repository-based data access.
- Generic Repository implementation.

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

The project is actively being developed. The current implementation focuses on the Student Management module, including complete CRUD operations, pagination, search, ordering, validation, localization, and standardized API response handling.

Planned improvements include:

- Expanding the application with additional school management modules.
- Authentication and Authorization.
- Unit and Integration Testing.
- Further enhancements to validation and API functionality.

## 👨‍💻 Author

**Mahmoud Nasr**

Computer Science and Artificial Intelligence Graduate | .NET Backend Developer
