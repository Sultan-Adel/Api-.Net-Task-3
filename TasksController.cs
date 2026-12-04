using System.Net;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs;
using TaskManagement.Web.Models;
using TaskManagement.Web.Services;

namespace TaskManagement.Web.Controllers;

/// <summary>MVC controller. It never touches the database: every action calls the /api/tasks endpoints.</summary>
[ApiExplorerSettings(IgnoreApi = true)]   // keep it out of Swagger
public class TasksController : Controller
{
    private readonly ITasksApiClient _api;

    public TasksController(ITasksApiClient api) => _api = api;

    // GET /Tasks?isCompleted=true&sortByDueDate=true
    public async Task<IActionResult> Index(bool? isCompleted, bool sortByDueDate)
    {
        var tasks = await _api.GetAllAsync(isCompleted, sortByDueDate);
        return View(new TaskListViewModel
        {
            Tasks = tasks,
            IsCompleted = isCompleted,
            SortByDueDate = sortByDueDate
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        try { return View(await _api.GetByIdAsync(id)); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return NotFound(); }
    }

    public IActionResult Create() => View(new SaveTaskDto());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaveTaskDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _api.CreateAsync(dto);
            TempData["Success"] = "Task created.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            AddApiErrors(ex);
            return View(dto);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var task = await _api.GetByIdAsync(id);
            ViewData["TaskId"] = id;
            return View(new SaveTaskDto
            {
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                DueDate = task.DueDate
            });
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return NotFound(); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SaveTaskDto dto)
    {
        ViewData["TaskId"] = id;
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _api.UpdateAsync(id, dto);
            TempData["Success"] = "Task updated.";
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return NotFound(); }
        catch (ApiException ex)
        {
            AddApiErrors(ex);
            return View(dto);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        try { return View(await _api.GetByIdAsync(id)); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return NotFound(); }
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _api.DeleteAsync(id);
            TempData["Success"] = "Task deleted.";
        }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return NotFound(); }

        return RedirectToAction(nameof(Index));
    }

    private void AddApiErrors(ApiException ex)
    {
        foreach (var error in ex.Errors)
            ModelState.AddModelError(string.Empty, error);
    }
}
