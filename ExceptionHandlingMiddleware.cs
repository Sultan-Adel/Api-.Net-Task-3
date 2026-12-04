using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.Exceptions;

namespace TaskManagement.Web.Middleware;

/// <summary>Turns service-layer exceptions into proper HTTP responses (ProblemDetails).</summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            await Write(context, StatusCodes.Status404NotFound, "Not found", ex.Message);
        }
        catch (BusinessValidationException ex)
        {
            await Write(context, StatusCodes.Status400BadRequest, "Validation failed", ex.Message);
        }
        catch (Exception ex) when (context.Request.Path.StartsWithSegments("/api"))
        {
            _logger.LogError(ex, "Unhandled exception");
            await Write(context, StatusCodes.Status500InternalServerError, "Server error", "An unexpected error occurred.");
        }
    }

    private static Task Write(HttpContext context, int status, string title, string detail)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail
        });
    }
}
