# Week 2 - Day 1: Generics and Advanced Collections

This project contains the practical work completed for Day 1 of Week 2 in the BinX Tech Backend Development Internship.

## Overview

Day 1 focused on using generics to create reusable and type-safe classes, as well as choosing suitable collection interfaces based on the operations that callers need.

A generic repository was created and tested using different types from the Week 1 Task Tracker domain.

## Work Completed

- Created a generic repository class using a type parameter.
- Added a generic constraint to allow reference types only.
- Implemented functionality for adding items to the repository.
- Implemented functionality for retrieving all stored items.
- Implemented functionality for finding an item using a predicate.
- Used `IReadOnlyList<T>` as the return type to prevent callers from modifying the repository collection directly.
- Tested the repository using both `User` and `TaskItem` objects from the Week 1 domain model.
- Practiced choosing between `IEnumerable<T>`, `IReadOnlyList<T>`, and `IList<T>`.

## Concepts Practiced

- Generic classes
- Type parameters
- Generic constraints
- Predicates
- Type safety
- Reusable code
- Collection interfaces
- Encapsulation

## Project Structure

```text
 Week2/
    Day1/
    ├── Generics_Collections/
    |   |----program.cs
    └── README.md
```

## Tools Used

- C#
- .NET SDK
- Visual Studio Code
- Git