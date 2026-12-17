# AcademicAgent

# Academic Agent - Mock API Server

## Project Description

Academic Agent is a university management system API prototype.

This project provides mock endpoints for managing students,
courses, and course enrollments.

## Technologies Used

- C#
- ASP.NET Core Web API
- Swagger
- OpenAPI
- In-Memory Mock Data

## API Endpoints

### Students

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/students | Get all students |
| GET | /api/students/{id} | Get student by ID |
| POST | /api/students | Add a new student |

### Courses

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/courses | Get all courses |
| GET | /api/courses/{id} | Get course by ID |

### Enrollments

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/enrollments | Get all enrollments |
| POST | /api/enrollments | Create a new enrollment |

## OpenAPI Documentation

Swagger UI:

/swagger

OpenAPI JSON:

/swagger/v1/swagger.json

## How to Run

```bash
dotnet restore
dotnet run --urls http://0.0.0.0:5000
```

## Important Note

This is a mock API server.
Data is stored in memory and resets when the application restarts.
