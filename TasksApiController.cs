using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Web.Controllers;

/// <summary>REST API for managing tasks. The MVC views consume these endpoints.</summary>
[ApiController]
[Route("api/tasks")]
[Produces("application/json")]
public class TasksApiController : ControllerBase
{
    private readonly ITaskService _service;

    public TasksApiController(ITaskService service) => _service = service;

    /// <summary>Get all tasks.</summary>
    /// <param name="isCompleted">Optional filter: true = completed only, false = pending only.</param>
    /// <param name="sortByDueDate">Set to true to sort by DueDate (ascending, tasks without due date last).</param>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetAll(
        [FromQuery] bool? isCompleted, [FromQuery] bool sortByDueDate = false)
        => Ok(await _service.GetAllAsync(isCompleted, sortByDueDate));

    /// <summary>Get a task by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    /// <summary>Create a new task. DueDate (if supplied) must be in the future.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskItemDto>> Create([FromBody] SaveTaskDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update an existing task.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemDto>> Update(int id, [FromBody] SaveTaskDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    /// <summary>Delete a task.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
