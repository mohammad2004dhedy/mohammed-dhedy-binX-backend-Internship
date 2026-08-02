using Microsoft.AspNetCore.Mvc;
using TaskTracker.Data;
using TaskTracker.DTOs;
using TaskTracker.Models;

namespace TaskTracker.Controllers;

[ApiController]
[Route("api/v1/tasks")]
public class TasksController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllTasks()
    {
        return Ok(TaskStore.Tasks);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetTaskById(int id)
    {
        var task = TaskStore.Tasks.FirstOrDefault(task => task.Id == id);

        if (task is null)
        {
            return NotFound(new
            {
                Message = $"Task with ID {id} was not found."
            });
        }

        return Ok(task);
    }

    [HttpPost]
    public IActionResult CreateTask(CreateTaskRequest request)
    {
        var userExists = TaskStore.Users.Any(user => user.Id == request.UserId);

        if (!userExists)
        {
            return BadRequest(new
            {
                Message = $"User with ID {request.UserId} does not exist."
            });
        }

        var task = new TaskItem
        {
            Id = TaskStore.GetNextTaskId(),
            Title = request.Title,
            IsCompleted = request.IsCompleted,
            UserId = request.UserId
        };

        TaskStore.Tasks.Add(task);

        return CreatedAtAction(
            nameof(GetTaskById),
            new { id = task.Id },
            task
        );
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateTask(int id, UpdateTaskRequest request)
    {
        var task = TaskStore.Tasks.FirstOrDefault(task => task.Id == id);

        if (task is null)
        {
            return NotFound(new
            {
                Message = $"Task with ID {id} was not found."
            });
        }

        var userExists = TaskStore.Users.Any(user => user.Id == request.UserId);

        if (!userExists)
        {
            return BadRequest(new
            {
                Message = $"User with ID {request.UserId} does not exist."
            });
        }

        task.Title = request.Title;
        task.IsCompleted = request.IsCompleted;
        task.UserId = request.UserId;

        return Ok(task);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteTask(int id)
    {
        var task = TaskStore.Tasks.FirstOrDefault(task => task.Id == id);

        if (task is null)
        {
            return NotFound(new
            {
                Message = $"Task with ID {id} was not found."
            });
        }

        TaskStore.Tasks.Remove(task);

        return NoContent();
    }
}
