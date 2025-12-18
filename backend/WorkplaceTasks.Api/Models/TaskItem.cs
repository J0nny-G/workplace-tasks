namespace WorkplaceTasks.Api.Models;

public enum TaskState { Pending, InProgress, Done }

public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public TaskState Status { get; set; }

    // ownership (para RBAC)
    public string CreatedByUserId { get; set; } = "";

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
