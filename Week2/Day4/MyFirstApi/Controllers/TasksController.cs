using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Data;
namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllTasks()
    {
        var result=TaskStore.Tasks.Select((task,index)=>
        new{
            Id=index+1,
            Title=task.GetTitle(),
            IsCompleted=task.GetIsCompleted()})
            .ToList();
            return Ok(result);
    }
    [HttpGet("{id:int}")]
    public IActionResult GetTaskById(int id)
    {
        if (id < 1 || id > TaskStore.Tasks.Count)
        {
            return NotFound(new{Message=$"task with id { id} was not found"});
        }
        var task = TaskStore.Tasks[id-1];
        return Ok(new {Id=id,Title=task.GetTitle(),IsCompleted=task.GetIsCompleted()});
    }
}