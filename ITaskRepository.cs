using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface ITaskRepository
{
    /// <param name="isCompleted">null = all tasks, true = completed only, false = pending only.</param>
    /// <param name="sortByDueDate">true = order by DueDate ascending (tasks without a due date last).</param>
    Task<IEnumerable<TaskItem>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false);

    Task<TaskItem?> GetByIdAsync(int id);

    Task<TaskItem> AddAsync(TaskItem task);

    Task UpdateAsync(TaskItem task);

    /// <returns>true if the task existed and was deleted.</returns>
    Task<bool> DeleteAsync(int id);
}
