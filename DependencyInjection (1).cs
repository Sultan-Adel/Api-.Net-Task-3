using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddServiceLayer(this IServiceCollection services)
    {
        services.AddScoped<ITaskService, TaskService>();
        return services;
    }
}
