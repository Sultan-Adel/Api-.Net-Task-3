using System.Reflection;
using Microsoft.OpenApi.Models;
using TaskManagement.Infrastructure;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Service;
using TaskManagement.Web.Middleware;
using TaskManagement.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC (views) + API controllers live in the same web project
builder.Services.AddControllersWithViews();

// Dependency Injection: repository (Infrastructure) and service (Service layer)
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection")!);
builder.Services.AddServiceLayer();

// The MVC views reach the API endpoints through this typed HttpClient
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<ITasksApiClient, TasksApiClient>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Task Management API",
        Version = "v1",
        Description = "CRUD endpoints for tasks. Supports filtering by IsCompleted and sorting by DueDate."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});

var app = builder.Build();

// Create the database on first run.
// For a real project use migrations instead: dotnet ef migrations add InitialCreate
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tasks}/{action=Index}/{id?}");

app.Run();
