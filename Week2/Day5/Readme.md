# Week 2 - Day 5: Middleware and Dependency Injection

This project contains the practical work completed for Day 5 of the BinX Tech Backend Development Internship.

## Overview

Day 5 focused on understanding the ASP.NET Core middleware pipeline and applying dependency injection inside the Web API project created on Day 4.(the day 5 code is in the same project on day 4 because the day 5 require to modify and update the day 4 project )

A custom middleware component was created to log incoming HTTP requests and outgoing response status codes. A task summary service was also created, registered in the dependency injection container, injected into the Tasks Controller, and used through a new API endpoint.

## Tasks Completed

- Created a custom request logging middleware
- Logged each incoming request method and path
- Logged each outgoing response status code
- Registered the custom middleware in the ASP.NET Core pipeline
- Tested the effect of middleware ordering
- Moved the middleware to the correct position in the pipeline
- Created a service interface
- Created a service class implementing the interface
- Registered the service in the dependency injection container
- Used the `Scoped` service lifetime
- Injected the service into `TasksController` using constructor injection
- Created a task summary response DTO
- Added a new endpoint that returns a summary of the available tasks
- Tested the endpoint using Swagger and Postman

## Project Structure

```text
MyFirstApi/
├── Controllers/
│   └── TasksController.cs
├── Data/
│   └── TaskStore.cs
├── DTOs/
│   └── TaskSummaryResponse.cs
├── Middleware/
│   └── RequestLoggingMiddleware.cs
├── Services/
│   ├── ITaskSummaryService.cs
│   └── TaskSummaryService.cs
├── Program.cs
└── MyFirstApi.csproj
```

## Custom Middleware

The `RequestLoggingMiddleware` class was created to log information about every HTTP request that passes through the application.

It logs:

- The HTTP request method
- The requested path
- The HTTP response status code

Example console output:

```text
Incoming Request: GET /api/tasks/summary
Response Status Code: 200
```

The middleware passes the request to the next component in the pipeline using:

```csharp
await _next(context);
```

## Middleware Registration

The custom middleware was registered in `Program.cs`.

The middleware was placed before HTTPS redirection and endpoint mapping so that it could observe incoming requests before they reached the API endpoints.

Example pipeline order:

```csharp
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();

app.MapControllers();
```

## Middleware Ordering Test

The middleware was deliberately placed after `UseHttpsRedirection` to observe how pipeline ordering affects request processing.

It was then moved before HTTPS redirection so that it could log requests before they were redirected or processed by later components.

This demonstrated that middleware executes in the exact order in which it is registered in `Program.cs`.

## Dependency Injection

A service was created to calculate a summary of the tasks stored in the application.

The Controller depends on the service interface instead of creating the service directly.



### Service Implementation

The `TaskSummaryService` calculates:

- Total number of tasks
- Number of completed tasks
- Number of pending tasks

## Service Registration

The service was registered in the dependency injection container using a Scoped lifetime.

A Scoped service creates one service instance for each HTTP request.

## Constructor Injection

The service was injected into `TasksController` through its constructor.

The ASP.NET Core dependency injection container automatically provides the registered `TaskSummaryService` implementation when the Controller is created.

## Task Summary Endpoint

A new Controller endpoint was added to return a summary of the tasks.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks/summary` | Returns the total, completed, and pending task counts |

### Request

```http
GET /api/tasks/summary
```


### Expected Status

```text
200 OK
```

## Existing Endpoints Tested

The request logging middleware was also tested using the existing Day 4 endpoints.

| Method | Endpoint | Expected Result |
|---|---|---|
| GET | `/api/tasks` | Returns all tasks |
| GET | `/api/tasks/1` | Returns one task |
| GET | `/api/tasks/100` | Returns `404 Not Found` |
| GET | `/minimal/tasks` | Returns all tasks |
| GET | `/minimal/tasks/1` | Returns one task |
| GET | `/minimal/tasks/100` | Returns `404 Not Found` |
| GET | `/api/tasks/summary` | Returns task summary |

## Running the Project

Navigate to the Web API project folder:

```bash
cd MyFirstApi
```


Run the project:

```bash
dotnet run
```

Open Swagger using the URL shown in the terminal:

```text
https://localhost:{port}/swagger
```

## Technologies and Tools Used

- C#
- .NET 10
- ASP.NET Core Web API
- Custom Middleware
- Dependency Injection
- Constructor Injection
- Swagger UI
- Postman
- Git
- GitHub

## Author

**Mohammed Nazmi Dhedy**

BinX Tech Backend Development Internship