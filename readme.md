# University Course Management System

This project is an ASP.NET Core Web API for managing a university's courses, students, and enrollments. It demonstrates the use of the Repository Pattern, Entity Framework Core, and best practices for API design, including the use of DTOs and FluentValidation.

## Features
- Manage Students: Create, update, delete, and list students.
- Manage Courses: Create, update, delete, and list courses.
- Manage Enrollments: Enroll students in courses, update, delete, and list enrollments.
- Uses DTOs for clean API contracts and to prevent over-posting.
- Implements the Repository Pattern for clean separation of concerns.
- Uses FluentValidation for input validation.
- Swagger/OpenAPI support for easy API testing and documentation.

## Technologies Used
- ASP.NET Core 9 Web API
- Entity Framework Core
- SQL Server (or any EF Core compatible database)
- FluentValidation
- Swagger (Swashbuckle)

## Getting Started
1. **Clone the repository**
2. **Configure the database connection** in `appsettings.json`.
3. **Run database migrations** (if needed):
   ```sh
   dotnet ef database update
   ```
4. **Run the API**:
   ```sh
   dotnet run --project University.Api
   ```
5. **Explore the API** using Swagger UI at `https://localhost:<port>/swagger`.

## Project Structure
- `Controllers/` - API endpoints for Students, Courses, and Enrollments
- `DTOs/` - Data Transfer Objects for API requests and responses
- `Models/` - Entity models for EF Core
- `Repositories/` - Repository interfaces and implementations
- `Mapping/` - Extension methods for mapping between entities and DTOs
- `Validators/` - FluentValidation validators for DTOs
- `Data/` - EF Core DbContext and migrations

## How It Works
- **Repository Pattern:** Abstracts data access logic, making the codebase more maintainable and testable.
- **DTOs:** Used for all API requests and responses to decouple the API contract from the database models and prevent over-posting.
- **FluentValidation:** Ensures all incoming data is validated before processing.
- **Swagger:** Provides interactive API documentation and testing interface.

## Extending the Project
- Add authentication and authorization (e.g., JWT, Identity).
- Implement pagination, filtering, and sorting for large datasets.
- Add unit and integration tests for controllers and repositories.
- Support for additional entities (e.g., instructors, departments).

## About
This project is designed for learning and demonstration purposes. It shows how to build a clean, maintainable, and testable ASP.NET Core Web API using modern best practices. You can extend it with authentication, authorization, or other features as needed.

---

**Author:** Sandeep Shrestha
