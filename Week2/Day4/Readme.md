# Week 2 - Day 4: ASP.NET Core Web API and Routing

This project contains the practical work completed for Day 4 of the BinX Tech Backend Development Internship.

## Overview

The purpose of Day 4 was to create and run an ASP.NET Core Web API, understand routing, and implement endpoints using both Controllers and Minimal APIs.

The project reuses the Task Tracker domain model created during Week 1 through a .NET project reference.

## Tasks Completed

- Created a new ASP.NET Core Web API project
- Added and configured Swagger UI
- Confirmed that the API runs successfully
- Added a project reference to the Week 1 domain project
- Reused the existing `TaskItem` model
- Created a Controller with two GET endpoints
- Created the same two endpoints using Minimal APIs
- Used route parameters to retrieve a task by ID
- Returned `404 Not Found` when the requested task ID does not exist
- Tested all endpoints using Postman
- Saved the requests inside a Postman collection
- Tested invalid ID requests using ID `100` for both the Controller and Minimal API endpoints

## Project Reference

The Web API project references the Week 1 Task Tracker domain project.

This allows the API to reuse the existing domain models without duplicating their code.

Example project reference command:

```bash
dotnet add reference ../../Week1/Day3/TaskTrackerDomain/TaskTrackerDomain.csproj
```

The domain models are imported using their namespace:

```csharp
using TaskTrackerDomain.Models;
```

## API Approaches

The same functionality was implemented using two different ASP.NET Core approaches:

### Controllers

The Controller approach organizes related endpoints inside a dedicated controller class using attributes such as:

```csharp
[ApiController]
[Route("api/[controller]")]
[HttpGet]
```

### Minimal APIs

The Minimal API approach defines endpoints directly inside `Program.cs` using methods such as:

```csharp
app.MapGet();
```

## Endpoints

### Controller Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks` | Returns all tasks |
| GET | `/api/tasks/{id}` | Returns one task by ID |

### Minimal API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/minimal/tasks` | Returns all tasks |
| GET | `/minimal/tasks/{id}` | Returns one task by ID |

## Endpoint Examples

### Get All Tasks Using Controller

```http
GET /api/tasks
```

Expected status:

```text
200 OK
```

### Get Task by ID Using Controller

```http
GET /api/tasks/1
```

Expected status:

```text
200 OK
```

### Get All Tasks Using Minimal API

```http
GET /minimal/tasks
```

Expected status:

```text
200 OK
```

### Get Task by ID Using Minimal API

```http
GET /minimal/tasks/1
```

Expected status:

```text
200 OK
```

## Invalid ID Testing

Invalid ID requests were tested using task ID `100`.

### Invalid Controller Request

```http
GET /api/tasks/100
```

Expected status:

```text
404 Not Found
```

Expected response:

```json
{
  "message": "Task with ID 100 was not found."
}
```

### Invalid Minimal API Request

```http
GET /minimal/tasks/100
```

Expected status:

```text
404 Not Found
```

Expected response:

```json
{
  "message": "Task with ID 100 was not found."
}
```

## Postman Testing

The following requests were created and tested in Postman:

1. Controller - Get All Tasks
2. Controller - Get Task by ID
3. Controller - Get Task with Invalid ID `100`
4. Minimal API - Get All Tasks
5. Minimal API - Get Task by ID
6. Minimal API - Get Task with Invalid ID `100`

All requests were saved inside a Postman collection.

## Swagger UI

Swagger UI was configured to view and test the API endpoints from the browser.

After running the project, Swagger can be opened using:

```text
https://localhost:{port}/swagger
```

The port number depends on the local project configuration.

## Running the Project

Navigate to the Web API project folder:

```bash
cd MyFirstApi
```

Run the project:

```bash
dotnet run
```
## Technologies and Tools Used

- C#
- .NET 10
- ASP.NET Core Web API
- Controllers
- Minimal APIs
- Swagger UI
- Postman
- Git

## Author

**Mohammed Nazmi Dhedy**

BinX Tech Backend Development Internship