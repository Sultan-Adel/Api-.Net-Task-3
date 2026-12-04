using TaskManagement.Core.DTOs;

namespace TaskManagement.Core.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskItemDto>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false);

    /// <exception cref="Exceptions.NotFoundException"/>
    Task<TaskItemDto> GetByIdAsync(int id);

    /// <exception cref="Exceptions.BusinessValidationException"/>
    Task<TaskItemDto> CreateAsync(SaveTaskDto dto);

    /// <exception cref="Exceptions.NotFoundException"/>
    /// <exception cref="Exceptions.BusinessValidationException"/>
    Task<TaskItemDto> UpdateAsync(int id, SaveTaskDto dto);

    /// <exception cref="Exceptions.NotFoundException"/>
    Task DeleteAsync(int id);
}
