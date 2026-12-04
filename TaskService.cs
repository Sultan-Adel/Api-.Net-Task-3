using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Service;

/// <summary>Business logic and validation. Talks to the database only through ITaskRepository.</summary>
public class TaskService : ITaskService
{
    private const int MaxTitleLength = 100;
    private const int MaxDescriptionLength = 500;

    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository) => _repository = repository;

    public async Task<IEnumerable<TaskItemDto>> GetAllAsync(bool? isCompleted = null, bool sortByDueDate = false)
    {
        var tasks = await _repository.GetAllAsync(isCompleted, sortByDueDate);
        return tasks.Select(ToDto).ToList();
    }

    public async Task<TaskItemDto> GetByIdAsync(int id)
    {
        var task = await _repository.GetByIdAsync(id)
                   ?? throw new NotFoundException($"Task with id {id} was not found.");
        return ToDto(task);
    }

    public async Task<TaskItemDto> CreateAsync(SaveTaskDto dto)
    {
        Validate(dto, validateDueDate: true);

        var task = new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = NormalizeDescription(dto.Description),
            IsCompleted = dto.IsCompleted,
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(task);
        return ToDto(task);
    }

    public async Task<TaskItemDto> UpdateAsync(int id, SaveTaskDto dto)
    {
        var task = await _repository.GetByIdAsync(id)
                   ?? throw new NotFoundException($"Task with id {id} was not found.");

        // The future-date rule applies only when the due date is being changed,
        // so an overdue task can still be edited / marked as completed.
        Validate(dto, validateDueDate: dto.DueDate != task.DueDate);

        task.Title = dto.Title.Trim();
        task.Description = NormalizeDescription(dto.Description);
        task.IsCompleted = dto.IsCompleted;
        task.DueDate = dto.DueDate;

        await _repository.UpdateAsync(task);
        return ToDto(task);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException($"Task with id {id} was not found.");
    }

    // ---------- helpers ----------

    private static void Validate(SaveTaskDto dto, bool validateDueDate)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Title))
            errors.Add("Title is required.");
        else if (dto.Title.Trim().Length > MaxTitleLength)
            errors.Add($"Title cannot exceed {MaxTitleLength} characters.");

        if (dto.Description is not null && dto.Description.Trim().Length > MaxDescriptionLength)
            errors.Add($"Description cannot exceed {MaxDescriptionLength} characters.");

        if (validateDueDate && dto.DueDate.HasValue)
        {
            var due = dto.DueDate.Value;
            var now = due.Kind == DateTimeKind.Utc ? DateTime.UtcNow : DateTime.Now;
            if (due <= now)
                errors.Add("DueDate must be in the future.");
        }

        if (errors.Count > 0)
            throw new BusinessValidationException(errors);
    }

    private static string? NormalizeDescription(string? description)
        => string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private static TaskItemDto ToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        IsCompleted = task.IsCompleted,
        CreatedAt = task.CreatedAt,
        DueDate = task.DueDate
    };
}
