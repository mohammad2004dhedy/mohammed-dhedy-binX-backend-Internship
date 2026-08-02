using TaskTracker.Models;

namespace TaskTracker.Data;

public static class TaskStore
{
    public static List<User> Users { get; } = new()
    {
        new User { Id = 1, Name = "Mohammed" },
        new User { Id = 2, Name = "Ahmad" }
    };

    public static List<TaskItem> Tasks { get; } = new()
    {
        new TaskItem
        {
            Id = 1,
            Title = "Study",
            IsCompleted = false,
            UserId = 1
        },
        new TaskItem
        {
            Id = 2,
            Title = "pray",
            IsCompleted = true,
            UserId = 1
        },
        new TaskItem
        {
            Id = 3,
            Title = "eat",
            IsCompleted = false,
            UserId = 2
        }
    };

    private static int _nextTaskId = 4;

    public static int GetNextTaskId()
    {
        return _nextTaskId++;
    }
}
