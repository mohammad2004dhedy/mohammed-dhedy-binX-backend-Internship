using MyFirstApi.DTOs;

namespace MyFirstApi.Services;

public interface ITaskSummaryService
{
    TaskSummaryResponse GetSummary();
}