using System.ComponentModel.DataAnnotations;
using WorkplaceTasks.Api.Models;

namespace WorkplaceTasks.Api.DTOs;

public record TaskResponseDto(
    Guid Id,
    string Title,
    string? Description,
    TaskState Status,
    string CreatedByUserId,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public class CreateTaskDto
{
    [Required, MinLength(3)]
    public string Title { get; set; } = "";

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskState Status { get; set; } = TaskState.Pending;
}

public class UpdateTaskDto
{
    [MinLength(3)]
    public string? Title { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskState? Status { get; set; }
}
