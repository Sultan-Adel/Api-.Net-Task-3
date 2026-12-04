using TaskManagement.Core.Entities;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Tests;

public class TaskRepositoryTests
{
    private static TaskItem NewTask(string title, bool completed = false, DateTime? due = null)
        => new() { Title = title, IsCompleted = completed, DueDate = due };

    [Fact]
    public async Task AddAsync_AssignsIdAndPersists()
    {
        var repo = new TaskRepository(TestDb.CreateContext());

        var added = await repo.AddAsync(NewTask("Write report"));

        Assert.True(added.Id > 0);
        Assert.NotNull(await repo.GetByIdAsync(added.Id));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenMissing()
    {
        var repo = new TaskRepository(TestDb.CreateContext());

        Assert.Null(await repo.GetByIdAsync(999));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTasks()
    {
        var repo = new TaskRepository(TestDb.CreateContext());
        await repo.AddAsync(NewTask("A"));
        await repo.AddAsync(NewTask("B", completed: true));

        var all = await repo.GetAllAsync();

        Assert.Equal(2, all.Count());
    }

    [Theory]
    [InlineData(true, "Done")]
    [InlineData(false, "Todo")]
    public async Task GetAllAsync_FiltersByIsCompleted(bool isCompleted, string expectedTitle)
    {
        var repo = new TaskRepository(TestDb.CreateContext());
        await repo.AddAsync(NewTask("Done", completed: true));
        await repo.AddAsync(NewTask("Todo", completed: false));

        var result = (await repo.GetAllAsync(isCompleted)).ToList();

        Assert.Single(result);
        Assert.Equal(expectedTitle, result[0].Title);
    }

    [Fact]
    public async Task GetAllAsync_SortsByDueDate_WithoutDueDateLast()
    {
        var repo = new TaskRepository(TestDb.CreateContext());
        await repo.AddAsync(NewTask("No due date"));
        await repo.AddAsync(NewTask("In 3 days", due: DateTime.Now.AddDays(3)));
        await repo.AddAsync(NewTask("Tomorrow", due: DateTime.Now.AddDays(1)));

        var titles = (await repo.GetAllAsync(sortByDueDate: true)).Select(t => t.Title).ToList();

        Assert.Equal(new[] { "Tomorrow", "In 3 days", "No due date" }, titles);
    }

    [Fact]
    public async Task UpdateAsync_SavesChanges()
    {
        var repo = new TaskRepository(TestDb.CreateContext());
        var task = await repo.AddAsync(NewTask("Old title"));

        task.Title = "New title";
        task.IsCompleted = true;
        await repo.UpdateAsync(task);

        var reloaded = await repo.GetByIdAsync(task.Id);
        Assert.Equal("New title", reloaded!.Title);
        Assert.True(reloaded.IsCompleted);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTask_AndReturnsTrue()
    {
        var repo = new TaskRepository(TestDb.CreateContext());
        var task = await repo.AddAsync(NewTask("Temp"));

        var deleted = await repo.DeleteAsync(task.Id);

        Assert.True(deleted);
        Assert.Null(await repo.GetByIdAsync(task.Id));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenMissing()
    {
        var repo = new TaskRepository(TestDb.CreateContext());

        Assert.False(await repo.DeleteAsync(123));
    }
}
