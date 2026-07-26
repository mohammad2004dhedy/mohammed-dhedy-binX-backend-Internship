# Week 1 - Day 4: Collections, LINQ, Async/Await and Exception Handling

This project contains the practical exercises completed for Day 4 of the BinX Tech Backend Development Internship.

## Project Overview

This console application practices working with collections, LINQ queries, asynchronous programming, and exception handling in C#.

The Day 4 project uses the `TaskItem` model created in the Day 3 Task Tracker project. A project reference was added from the Day 4 project to the Day 3 project, allowing the existing model to be reused without copying its code.

## Topics Covered

- Generic collections using `List<T>`
- LINQ filtering using `Where`
- LINQ projection using `Select`
- LINQ aggregation using `Count`
- Asynchronous programming using `async` and `await`
- Simulating an I/O operation using `Task.Delay`
- Exception handling using `try` and `catch`
- Handling a specific `FormatException`
- Referencing another .NET project

## Tasks Completed

### 1. Created a Collection of Objects

Created a `List<TaskItem>` containing eight task objects with different titles and completion statuses.


### 2. LINQ Filter Query

Used the `Where` method to filter the list and return only completed tasks.


### 3. LINQ Projection Query

Used the `Select` method to create a new list containing only the task titles.

### 4. LINQ Aggregation Query

Used the `Count` method to calculate the total number of tasks.


### 5. Async Method

Created an asynchronous method that uses `Task.Delay` to simulate an I/O operation and returns a result.
The method is called and awaited .

### 6. Exception Handling

Used `try` and `catch` to handle invalid numeric input from the user.

## Day 3 Project Reference

The Day 4 console project references the Day 3 Task Tracker project to access the existing `TaskItem` model.

This allows the Day 4 project to create and use `TaskItem` objects directly from the Day 3 project.


## Technologies Used
- .NET SDK
- LINQ
- Git
- Vs code

## Author

**Mohammed Nazmi Dhedy**

BinX Tech Backend Development Internship