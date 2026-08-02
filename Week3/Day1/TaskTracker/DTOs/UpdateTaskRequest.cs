using System.ComponentModel.DataAnnotations;

namespace TaskTracker.DTOs;

public class UpdateTaskRequest
{
    [Required(ErrorMessage = "Task title is required.")]
    [StringLength(100, ErrorMessage = "Task title cannot be longer than 100 characters.")]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "User ID must be greater than 0.")]
    public int UserId { get; set; }
}
