# Week 1 - Day 3: Object-Oriented Programming

This project contains the practical exercises completed for Day 3 of the BinX Tech Backend Development Internship.

## Project Overview

A simple Task Tracker domain model built using C# object-oriented programming concepts.

The project models users and their assigned tasks while demonstrating encapsulation, interfaces, records, object relationships, and polymorphism.

## Topics Covered

- Classes and objects
- Constructors
- Properties and private setters
- Encapsulation
- Interfaces
- Records
- Object relationships
- Polymorphism
- Input validation

## Domain Model

### User

Represents a user in the task-tracking system.

A user can:

- Store a name
- Have multiple assigned tasks
- Add new tasks
- Display user information

### TaskItem

Represents a task assigned to a user.

A task can:

- Store a title
- Track its completion status
- Be marked as completed
- Change its title
- Display task information

### CreateTaskRequest

A record used to transfer the required data when creating a new task.

### IDisplayable

An interface that defines the `DisplayInfo()` method.

Both `User` and `TaskItem` implement this interface, allowing the same method to work with different object types through polymorphism.

## OOP Concepts Applied

### Encapsulation

Properties use private Access modifier to prevent direct modification from outside their classes.

Constructors validate the provided data and prevent objects from being created with invalid values.

### Object Relationship

The `User` class contains a collection of `TaskItem` objects, representing the relationship between a user and their tasks.

### Polymorphism

A method that accepts an `IDisplayable` object can display information for both users and tasks without depending on a specific class.

## Project Structure

```text
TaskTrackerDomain/
├── DTOs/
│   └── CreateTaskRequest.cs
├── Interfaces/
│   └── IDisplayable.cs
├── Models/
│   ├── TaskItem.cs
│   └── User.cs
├── Program.cs
└── TaskTrackerDomain.csproj
```
Technologies Used
- .NET SDK
- vs code
- Git