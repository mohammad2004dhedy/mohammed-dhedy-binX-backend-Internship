using Microsoft.AspNetCore.Mvc;
using TaskTracker.Data;

namespace TaskTracker.Controllers;

[ApiController]
[Route("api/v1/users")]
public class UsersController : ControllerBase
{
    [HttpGet("{userId:int}/tasks")]
    public IActionResult GetUserTasks(int userId)
    {
        var userExists = TaskStore.Users.Any(user => user.Id == userId);

        if (!userExists)
        {
            return NotFound(new
            {
                Message = $"User with ID {userId} was not found."
            });
        }

        var tasks = TaskStore.Tasks
            .Where(task => task.UserId == userId)
            .ToList();

        return Ok(tasks);
    }
}
