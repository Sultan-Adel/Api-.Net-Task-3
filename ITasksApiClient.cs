using TaskManagement.Core.DTOs;

namespace TaskManagement.Web.Services;

/// <summary>Used by the MVC controller to call the /api/tasks endpoints.</summary>
public interface ITasksApiClient
{
    Task<List<TaskItemDto>> GetAllAsync(bool? isCompleted, bool sortByDueDate);
    Task<TaskItemDto> GetByIdAsync(int id);
    Task<TaskItemDto> CreateAsync(SaveTaskDto dto);
    Task<TaskItemDto> UpdateAsync(int id, SaveTaskDto dto);
    Task DeleteAsync(int id);
}
