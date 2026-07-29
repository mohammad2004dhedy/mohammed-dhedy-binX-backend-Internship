# BinX Tech Backend Development Internship - Week 2

This repository contains the exercises and practical work completed during Week 2 of the BinX Tech Backend Development Internship.

Week 2 focused on advanced C# concepts and the foundations of ASP.NET Core Web API development. The work included generics, advanced LINQ, asynchronous programming, concurrency, routing, Controllers, Minimal APIs, middleware, and dependency injection.

## Week 2 Topics

- Generic methods and classes
- Generic constraints
- Collection interfaces
- Advanced LINQ
- Deferred and immediate execution
- Grouping and joining collections
- Flattening nested collections
- Async and await
- Concurrent asynchronous operations
- Cancellation tokens
- ASP.NET Core Web API
- Controllers and Minimal APIs
- Routing and route parameters
- HTTP methods
- Swagger UI
- Postman testing
- Middleware pipeline
- Middleware ordering
- Dependency injection
- Service lifetimes
- Constructor injection

## Repository Structure

```text
Week2/
├── Day1/
├── Day2/
├── Day3/
├── Day4/
├── Day5/
└── README.md
```

## Day 1 - Generics and Advanced Collections

Day 1 focused on creating reusable and type-safe C# code using generics.

### Work Completed

- Reviewed the purpose of generics
- Created generic methods
- Created generic classes
- Used type parameters
- Applied generic constraints
- Used the `where T : class` constraint
- Created a generic repository
- Added methods for adding, retrieving, and finding items
- Reused the generic repository with different domain types
- Returned collection data using `IReadOnlyList<T>`
- Compared different collection interfaces

### Collection Interfaces Reviewed

#### `IEnumerable<T>`

Used when callers only need to iterate through a sequence.

#### `IReadOnlyList<T>`

Used when callers need to:

- Iterate through items
- Access items by index
- Read the item count
- Avoid modifying the returned collection

#### `IList<T>`

Used when callers need full collection modification, including:

- Adding items
- Removing items
- Replacing items
- Accessing items by index

### Concepts Practiced

- Generics
- Generic methods
- Generic classes
- Type parameters
- Generic constraints
- Type safety
- Reusable code
- Collection interfaces
- Read-only collections

## Day 2 - Advanced LINQ and Deferred Execution

Day 2 focused on advanced LINQ operations and understanding when LINQ queries are executed.

### Work Completed

- Demonstrated deferred LINQ execution
- Demonstrated immediate execution using `ToList`
- Modified source data before enumerating a deferred query
- Used `GroupBy` to group related items
- Used `Join` to combine two related collections
- Used `SelectMany` to flatten nested collections
- Reviewed common LINQ performance issues
- Avoided unnecessary early materialization
- Materialized query results when they needed to be reused

### LINQ Operations Practiced

- `Where`
- `Select`
- `GroupBy`
- `Join`
- `SelectMany`
- `Count`
- `Sum`
- `ToList`

### Deferred Execution

LINQ queries created using operations such as `Where`, `Select`, and `OrderBy` do not execute immediately.

They execute when the result is enumerated using operations such as:

```csharp
foreach
ToList()
ToArray()
Count()
```

### Immediate Execution

Calling `ToList()` stores the query result immediately and prevents later changes to the source collection from affecting the stored result.

### Concepts Practiced

- Deferred execution
- Immediate execution
- Query materialization
- Grouping data
- Joining collections
- Flattening nested collections
- LINQ performance

## Day 3 - Async/Await and Concurrency

Day 3 focused on asynchronous programming and running independent operations concurrently.

### Work Completed

- Created asynchronous methods returning `Task`
- Created asynchronous methods returning `Task<T>`
- Used `async` and `await`
- Avoided `.Result` and `.Wait()`
- Followed the async-all-the-way pattern
- Created three independent simulated asynchronous operations
- Ran the operations sequentially
- Measured their sequential execution time
- Ran the operations concurrently using `Task.WhenAll`
- Compared sequential and concurrent execution times
- Added a `CancellationToken`
- Demonstrated cancelling a running asynchronous operation
- Handled `OperationCanceledException`


### Concurrent Execution

Independent asynchronous operations were started first and then awaited together:

```csharp
await Task.WhenAll(task1, task2, task3);
```

This reduced the total execution time to approximately the duration of the slowest operation instead of the combined duration of all operations.

### Cancellation

A `CancellationToken` was passed to asynchronous methods so that long-running operations could stop when cancellation was requested.

### Concepts Practiced

- `Task`
- `Task<T>`
- `async`
- `await`
- `Task.WhenAll`
- Concurrent execution
- Cancellation tokens
- `OperationCanceledException`

## Day 4 - ASP.NET Core Web API and Routing

Day 4 focused on creating the first ASP.NET Core Web API and implementing endpoints using Controllers and Minimal APIs.

### Work Completed

- Created a new ASP.NET Core Web API project
- Configured Swagger UI
- Confirmed that the API runs successfully
- Added a project reference to the Week 1 domain project
- Reused the existing `TaskItem` model
- Created two Controller endpoints
- Created the same two endpoints using Minimal APIs
- Added route parameters
- Returned one task by ID
- Returned `404 Not Found` for invalid IDs
- Tested all endpoints using Postman
- Saved the requests inside a Postman collection
- Tested invalid ID `100` using both API approaches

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

### Invalid ID Requests

The following requests were tested using ID `100`:

```http
GET /api/tasks/100
```

```http
GET /minimal/tasks/100
```

Both requests returned:

```text
404 Not Found
```

### Concepts Practiced

- ASP.NET Core Web API
- Controllers
- Minimal APIs
- Route parameters
- HTTP GET
- Status codes
- Swagger UI
- Postman

## Day 5 - Middleware and Dependency Injection

Day 5 focused on understanding the ASP.NET Core request pipeline and managing dependencies using the built-in dependency injection container.

### Work Completed

- Created a custom request logging middleware
- Logged request methods and paths
- Logged response status codes
- Registered the middleware in `Program.cs`
- Tested incorrect middleware ordering
- Corrected the middleware position
- Created `ITaskSummaryService`
- Created `TaskSummaryService`
- Created `TaskSummaryResponse`
- Registered the service using a Scoped lifetime
- Injected the service into `TasksController`
- Added a task summary endpoint
- Tested the endpoint using Swagger and Postman

### Middleware Logging

The middleware logs information such as:

```text
Incoming Request: GET /api/tasks/summary
Response Status Code: 200
```



### Task Summary Endpoint

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/tasks/summary` | Returns total, completed, and pending task counts |


### Concepts Practiced

- Middleware pipeline
- Middleware ordering
- Custom middleware
- Dependency injection
- Service interfaces
- Service implementations
- Scoped lifetime
- Constructor injection

## Week 2 API Endpoints

| Type | Method | Endpoint | Description |
|---|---|---|---|
| Controller | GET | `/api/tasks` | Returns all tasks |
| Controller | GET | `/api/tasks/{id}` | Returns one task by ID |
| Controller | GET | `/api/tasks/summary` | Returns task statistics |
| Minimal API | GET | `/minimal/tasks` | Returns all tasks |
| Minimal API | GET | `/minimal/tasks/{id}` | Returns one task by ID |

## Week 2 Deliverables

The Week 2 work includes:

- A generic repository with generic constraints
- Advanced LINQ exercises
- Grouping, joining, and flattening examples
- A deferred execution demonstration
- An async and concurrency demonstration
- Sequential and concurrent execution comparison
- Cancellation token handling
- An ASP.NET Core Web API project
- Controller endpoints
- Minimal API endpoints
- Swagger UI configuration
- A Postman collection
- Invalid ID testing
- Custom request logging middleware
- Middleware ordering testing
- A dependency-injected service
- A task summary endpoint

## Project Reference

The ASP.NET Core Web API project reuses the Task Tracker domain model created in Week 1 through a .NET project reference.



## Running the Projects

Navigate to the project folder containing the `.csproj` file:

```bash
cd Week2/Day4/MyFirstApi
```

Run the project:

```bash
dotnet run
```

Open Swagger:

```text
https://localhost:{port}/swagger
```

## Technologies and Tools Used

- C#
- .NET 10
- ASP.NET Core Web API
- LINQ
- Generics
- Async/Await
- Controllers
- Minimal APIs
- Middleware
- Dependency Injection
- Swagger UI
- Postman
- Visual Studio Code
- Git
- GitHub

## Author

**Mohammed Nazmi Dhedy**

BinX Tech Backend Development Internship