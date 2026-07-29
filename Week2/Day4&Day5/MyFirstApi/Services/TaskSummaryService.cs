using MyFirstApi.Data;
using MyFirstApi.DTOs;

namespace MyFirstApi.Services;

public class TaskSummaryService : ITaskSummaryService
{
    public TaskSummaryResponse GetSummary()
    {
        int totalTasks = TaskStore.Tasks.Count;

        int completedTasks = TaskStore.Tasks
            .Count(task => task.GetIsCompleted());

        int pendingTasks = totalTasks - completedTasks;

        return new TaskSummaryResponse(
            totalTasks,
            completedTasks,
            pendingTasks
        );
    }
}