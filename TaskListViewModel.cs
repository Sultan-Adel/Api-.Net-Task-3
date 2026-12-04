using TaskManagement.Core.DTOs;

namespace TaskManagement.Web.Models;

public class TaskListViewModel
{
    public List<TaskItemDto> Tasks { get; set; } = new();
    public bool? IsCompleted { get; set; }
    public bool SortByDueDate { get; set; }
}
