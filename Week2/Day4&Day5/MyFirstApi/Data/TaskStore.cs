using TaskTrackerDomain.Models;
namespace MyFirstApi.Data;
public static class TaskStore
{
    public static IReadOnlyList<TaskItem> Tasks {get;}=CreateTasks();
    private static List<TaskItem> CreateTasks()
    {
        List<TaskItem> tasks = new()
        {
            new TaskItem("study"),
            new TaskItem("pray"),
            new TaskItem("eat"),
            new TaskItem("shower"),
        };
        tasks[0].CompleteTask();
        return tasks;
    }
}