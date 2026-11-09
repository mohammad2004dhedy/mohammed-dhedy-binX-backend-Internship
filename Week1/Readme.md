# BinX Tech Backend Development Internship - Week 1

This repository contains the exercises and practical work completed during Week 1 of the BinX Tech Backend Development Internship.

Week 1 focused on setting up the .NET development environment, reviewing C# fundamentals, applying object-oriented programming concepts, working with collections and LINQ, using async/await, handling exceptions, and practicing a professional Git and GitHub workflow.

## Week 1 Topics

- .NET SDK and development environment setup
- C# variables and data types
- Value types and reference types
- Control flow
- Nullable reference types
- Object-oriented programming
- Classes, records, and interfaces
- Encapsulation and polymorphism
- Collections and LINQ
- Async/await
- Exception handling
- Git and GitHub workflow
- Feature branches and pull requests

## Repository Structure

```text
Week1/
├── Day1/
├── Day2/
├── Day3/
├── Day4/
├── Day5/
└── README.md
```

## Day 1 - Environment Setup

Day 1 focused on preparing and verifying the .NET development environment.

### Work Completed

- Installed and verified the .NET SDK
- Configured Visual Studio Code for C# development
- Used the `dotnet` CLI
- Created a simple .NET console application
- Built and ran the console application
- Printed basic information such as a name and the current date

### Commands Practiced

```bash
dotnet --version
dotnet --list-sdks
dotnet new console
dotnet build
dotnet run
```

### Tools Used

- .NET SDK
- C#
- Visual Studio Code
- C# Dev Kit
- Terminal

## Day 2 - C# Fundamentals

Day 2 focused on reviewing and applying the main C# language fundamentals.

### Work Completed

- Created value-type variables
- Created reference-type variables
- Printed variable types using `GetType()`
- Demonstrated the difference between value types and reference types
- Used variables and type inference
- Applied control flow using conditions and loops
- Created a grade classifier using a switch expression
- Read input from the user
- Handled nullable reference types safely

### Topics Practiced

- `int`, `bool`, `char`, and other value types
- `string`, arrays, and objects as reference types
- `if` and `else`
- Switch expressions
- `for`, `foreach`, and `while`
- `string?`
- Null checking
- `GetType()`

### Tools Used

- C#
- .NET Console Application
- Visual Studio Code
- Git
- GitHub

## Day 3 - Object-Oriented Programming

Day 3 focused on building a small Task Tracker domain model using object-oriented programming concepts.

### Work Completed

- Created a `User` class
- Created a `TaskItem` class
- Created a record for transferring task data
- Created an interface shared by different classes
- Added constructors that validate the initial object state
- Used private setters to protect object data
- Created a relationship between users and tasks
- Demonstrated polymorphism through an interface
- Applied input validation and encapsulation

### Main Components

#### User

Represents a user in the Task Tracker system.

A user can:

- Store a name
- Have multiple tasks
- Add tasks
- Display user information

#### TaskItem

Represents a task in the system.

A task can:

- Store a title
- Track its completion status
- Be marked as completed
- Display task information

#### CreateTaskRequest

A record used to transfer the data required to create a new task.

#### IDisplayable

An interface that defines a common method for displaying object information.

### Concepts Practiced

- Classes and objects
- Constructors
- Records
- Interfaces
- Encapsulation
- Private setters
- Object relationships
- Polymorphism
- Validation

### Tools Used

- C#
- .NET Console Application
- Visual Studio Code
- Git
- GitHub

## Day 4 - Collections, LINQ, Async/Await and Exception Handling

Day 4 used the Task Tracker domain model from Day 3 to practice collections, LINQ queries, asynchronous programming, and exception handling.

The Day 4 project includes a project reference to the Day 3 project, allowing it to reuse the existing `TaskItem` model without copying the model code.

### Work Completed

- Created a list containing eight `TaskItem` objects
- Added different task titles and completion statuses
- Used LINQ to filter completed tasks
- Used LINQ to select task titles
- Used LINQ to count tasks
- Created an asynchronous method
- Used `Task.Delay` to simulate an I/O operation
- Called the asynchronous method using `await`
- Used `try` and `catch`
- Handled a specific `FormatException`

### LINQ Operations Practiced

- `Where`
- `Select`
- `Count`
- `ToList`

### Day 3 Project Reference

The Day 4 project references the Day 3 Task Tracker project.

```bash
dotnet add reference ../../Day3/TaskTrackerDomain/TaskTrackerDomain.csproj
```

The Day 3 models are imported using their namespace:

```csharp
using TaskTrackerDomain.Models;
```

### Concepts Practiced

- `List<T>`
- LINQ filtering
- LINQ projection
- LINQ aggregation
- `async`
- `await`
- `Task`
- `Task.Delay`
- `try`
- `catch`
- `FormatException`
- Project references

### Tools Used

- C#
- .NET
- LINQ
- Visual Studio Code
- Git
- GitHub

## Day 5 - Git and GitHub Workflow

Day 5 focused on organizing and submitting the Week 1 work using Git and GitHub.

### Work Completed

- Initialized Git in the Week 1 project
- Connected the local repository to GitHub
- Created a feature branch
- Added the work completed during the week
- Used clear and specific commit messages
- Pushed the feature branch to GitHub
- Opened a pull request into the `main` branch
- Added a pull request description summarizing the Week 1 work
- Requested the mentor as a reviewer

### Git Workflow Practiced

1. Create or switch to a feature branch
2. Stage the changed files
3. Commit the changes
4. Push the branch to GitHub
5. Open a pull request into `main`
6. Request a code review
``

### Tools Used

- Git
- GitHub
- Visual Studio Code

## Week 1 Deliverables

The repository includes:

- A verified .NET development environment
- A console application demonstrating C# fundamentals
- Exercises for value types and reference types
- Control-flow and nullable-reference-type exercises
- A small object-oriented Task Tracker domain model
- Classes, records, interfaces, and polymorphism
- A collection containing multiple domain objects
- LINQ filter, projection, and aggregation queries
- An asynchronous method using `Task.Delay`
- Exception handling using a specific exception type
- A feature branch with clear commit history
- A pull request summarizing the completed work

## Technologies and Tools

- C#
- .NET SDK
- .NET Console Applications
- LINQ
- Visual Studio Code
- C# Dev Kit
- Git
- GitHub

## Running the Project
Build the project:

```bash
dotnet build
```

Run the project:

```bash
dotnet run
```

For projects located inside an additional project folder, navigate to the folder containing the `.csproj` file before running the commands.

## Author

**Mohammed Nazmi Dhedy**

BinX Tech Backend Development Internship