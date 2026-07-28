# Week 2 - Day 3: Async/Await and Concurrency

This folder contains the practical work completed during Day 3 of Week 2 in the BinX Tech Backend Development Internship.

## Overview

Day 3 focused on asynchronous programming in C#, running independent operations concurrently, comparing execution times, and cancelling a running operation.

## Tasks Completed

### 1. Created Three Asynchronous Methods

Created three async methods that simulate loading data from different sources:

- Database
- External API
- File

Each method uses `Task.Delay` to simulate an asynchronous I/O operation.

### 2. Sequential Execution

Called the three async methods one after another using individual `await` statements.

This demonstrates that each operation waits for the previous operation to finish before starting.

### 3. Concurrent Execution

Started the three async operations together and waited for all of them using:

```csharp
Task.WhenAll()
```

This demonstrates how independent operations can run concurrently and reduce the total execution time.

### 4. Execution Time Comparison

Used `Stopwatch` to measure and compare:

- Sequential execution time
- Concurrent execution time

The concurrent version completes faster because all operations start together.

### 5. CancellationToken

Added a `CancellationToken` parameter to the database operation.

Used `CancellationTokenSource` to cancel the operation before it completed and handled the cancellation using:

```csharp
OperationCanceledException
```

## Concepts Applied

- `async`
- `await`
- `Task`
- `Task<T>`
- Sequential asynchronous execution
- Concurrent asynchronous execution
- `Task.WhenAll`
- `Stopwatch`
- `CancellationToken`
- `CancellationTokenSource`
- Exception handling

## Project Structure

```text
Day3/
└── AsyncAwait/
    ├── bin/
    ├── obj/
    ├── AsyncAwait.csproj
    ├── Program.cs
    └── Readme.md
```

## Files

### `Program.cs`

Contains the async methods, sequential execution, concurrent execution, execution-time measurement, and cancellation demonstration.

### `AsyncAwait.csproj`

Contains the .NET project configuration.

## Tools Used

- .NET SDK
- Visual Studio Code
- Git

## Running the Project

```bash
cd Week2/Day3/AsyncAwait
dotnet run
```

## Author

**Mohammed Nazmi Dhedy**

BinX Tech Backend Development Internship