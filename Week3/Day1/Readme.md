# Week 3 - Day 1: REST API Design

## Overview

In this task, I created a simple REST API for a Task Tracker. I used `tasks` as the main resource and `users` as a related resource.

## Tasks Completed

- Created an endpoint to get all tasks.
- Created an endpoint to get one task by ID.
- Created an endpoint to add a new task.
- Created an endpoint to update a task.
- Created an endpoint to delete a task.
- Added a nested endpoint to get all tasks that belong to one user.
- Added validation for the task title and user ID.
- Returned the correct status codes such as `200`, `201`, `204`, `400`, and `404`.
- Used `/api/v1` as the API versioning convention.
- Added success and error requests in the `.http` file for testing.
- Added Swagger UI to view and test the API endpoints.

## Swagger UI

After running the project, Swagger can be opened using:

```text
http://localhost:5015/swagger
```

## Endpoints

| Method | Endpoint | Success | Error |
|---|---|---|---|
| GET | `/api/v1/tasks` | `200 OK` | `500 Internal Server Error` |
| GET | `/api/v1/tasks/{id}` | `200 OK` | `404 Not Found` |
| POST | `/api/v1/tasks` | `201 Created` | `400 Bad Request` |
| PUT | `/api/v1/tasks/{id}` | `200 OK` | `400 Bad Request` or `404 Not Found` |
| DELETE | `/api/v1/tasks/{id}` | `204 No Content` | `404 Not Found` |
| GET | `/api/v1/users/{userId}/tasks` | `200 OK` | `404 Not Found` |

## Concepts Applied

- REST resource naming
- HTTP methods
- HTTP status codes
- API versioning
- Nested resources
- CRUD operations
- Model validation
- Route parameters
- LINQ methods
- In-memory collections

## Tools Used

- C#
- .NET 10
- ASP.NET Core Web API
- Swagger UI
- Visual Studio Code
- Postman
- Git

# Mohammed dhedy
