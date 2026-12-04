using TaskManagement.Core.DTOs;
using TaskManagement.Core.Exceptions;
using TaskManagement.Infrastructure.Repositories;
using TaskManagement.Service;

namespace TaskManagement.Tests;

public class TaskServiceTests
{
    private static TaskService CreateService() => new(new TaskRepository(TestDb.CreateContext()));

    [Fact]
    public async Task CreateAsync_WithFutureDueDate_Succeeds()
    {
        var service = CreateService();

        var created = await service.CreateAsync(new SaveTaskDto
        {
            Title = "  Prepare demo  ",
            DueDate = DateTime.Now.AddDays(2)
        });

        Assert.True(created.Id > 0);
        Assert.Equal("Prepare demo", created.Title);   // trimmed
    }

    [Fact]
    public async Task CreateAsync_WithPastDueDate_Throws()
    {
        var service = CreateService();

        var ex = await Assert.ThrowsAsync<BusinessValidationException>(() =>
            service.CreateAsync(new SaveTaskDto { Title = "Late", DueDate = DateTime.Now.AddDays(-1) }));

        Assert.Contains("future", ex.Message);
    }

    [Fact]
    public async Task CreateAsync_WithoutDueDate_Succeeds()
    {
        var service = CreateService();

        var created = await service.CreateAsync(new SaveTaskDto { Title = "No due date" });

        Assert.Null(created.DueDate);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_WithEmptyTitle_Throws(string title)
    {
        var service = CreateService();

        await Assert.ThrowsAsync<BusinessValidationException>(() =>
            service.CreateAsync(new SaveTaskDto { Title = title }));
    }

    [Fact]
    public async Task CreateAsync_WithTooLongTitle_Throws()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<BusinessValidationException>(() =>
            service.CreateAsync(new SaveTaskDto { Title = new string('x', 101) }));
    }

    [Fact]
    public async Task GetByIdAsync_Throws_WhenMissing()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(42));
    }

    [Fact]
    public async Task UpdateAsync_ChangesTask()
    {
        var service = CreateService();
        var created = await service.CreateAsync(new SaveTaskDto { Title = "Before" });

        var updated = await service.UpdateAsync(created.Id, new SaveTaskDto { Title = "After", IsCompleted = true });

        Assert.Equal("After", updated.Title);
        Assert.True(updated.IsCompleted);
    }

    [Fact]
    public async Task UpdateAsync_Throws_WhenMissing()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateAsync(42, new SaveTaskDto { Title = "x" }));
    }

    [Fact]
    public async Task DeleteAsync_RemovesTask()
    {
        var service = CreateService();
        var created = await service.CreateAsync(new SaveTaskDto { Title = "Delete me" });

        await service.DeleteAsync(created.Id);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(created.Id));
    }
}
