namespace MyFirstApi.DTOs;

public record TaskSummaryResponse(
    int TotalTasks,
    int CompletedTasks,
    int PendingTasks
);