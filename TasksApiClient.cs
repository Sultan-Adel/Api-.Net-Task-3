using System.Text.Json;
using TaskManagement.Core.DTOs;

namespace TaskManagement.Web.Services;

public class TasksApiClient : ITasksApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _accessor;

    public TasksApiClient(HttpClient http, IHttpContextAccessor accessor)
    {
        _http = http;
        _accessor = accessor;
    }

    // The API lives in the same application, so the base address is taken from the current request
    // (no hard-coded port).
    private string BaseUrl
    {
        get
        {
            var request = _accessor.HttpContext!.Request;
            return $"{request.Scheme}://{request.Host}/api/tasks";
        }
    }

    public async Task<List<TaskItemDto>> GetAllAsync(bool? isCompleted, bool sortByDueDate)
    {
        var query = new List<string>();
        if (isCompleted.HasValue) query.Add($"isCompleted={isCompleted.Value.ToString().ToLowerInvariant()}");
        if (sortByDueDate) query.Add("sortByDueDate=true");

        var url = query.Count > 0 ? $"{BaseUrl}?{string.Join("&", query)}" : BaseUrl;
        var response = await _http.GetAsync(url);
        await EnsureSuccess(response);
        return await response.Content.ReadFromJsonAsync<List<TaskItemDto>>() ?? new();
    }

    public async Task<TaskItemDto> GetByIdAsync(int id)
    {
        var response = await _http.GetAsync($"{BaseUrl}/{id}");
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<TaskItemDto>())!;
    }

    public async Task<TaskItemDto> CreateAsync(SaveTaskDto dto)
    {
        var response = await _http.PostAsJsonAsync(BaseUrl, dto);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<TaskItemDto>())!;
    }

    public async Task<TaskItemDto> UpdateAsync(int id, SaveTaskDto dto)
    {
        var response = await _http.PutAsJsonAsync($"{BaseUrl}/{id}", dto);
        await EnsureSuccess(response);
        return (await response.Content.ReadFromJsonAsync<TaskItemDto>())!;
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"{BaseUrl}/{id}");
        await EnsureSuccess(response);
    }

    // Reads ProblemDetails / ValidationProblemDetails and turns them into an ApiException
    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var errors = new List<string>();
        try
        {
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("errors", out var errorsElement) && errorsElement.ValueKind == JsonValueKind.Object)
            {
                foreach (var field in errorsElement.EnumerateObject())
                    foreach (var message in field.Value.EnumerateArray())
                        errors.Add(message.GetString() ?? string.Empty);
            }
            else if (root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
            {
                errors.Add(detail.GetString()!);
            }
            else if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
            {
                errors.Add(title.GetString()!);
            }
        }
        catch (JsonException) { /* body was not JSON */ }

        if (errors.Count == 0)
            errors.Add($"The API returned {(int)response.StatusCode} ({response.ReasonPhrase}).");

        throw new ApiException(response.StatusCode, errors);
    }
}
