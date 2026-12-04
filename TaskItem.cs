namespace TaskManagement.Core.Entities;

public class TaskItem
{
    public int Id { get; set; }                                   // Primary Key
    public string Title { get; set; } = string.Empty;             // Max length 100
    public string? Description { get; set; }                      // Max length 500
    public bool IsCompleted { get; set; }                         // Status of the task
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;    // Default: current date
    public DateTime? DueDate { get; set; }                        // Optional
}
