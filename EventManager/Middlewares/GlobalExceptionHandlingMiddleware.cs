using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace EventManager.Middlewares;

/// <summary>
/// GlobalExceptionHandlingMiddleware is a middleware class that intercepts all unhandled exceptions.
/// </summary>
/// P.S. Get from exception handle lesson
public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Base constructor
    /// </summary>
    /// <param name="next">default param</param>
    /// <param name="logger">logger</param>
    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Wrap next with try catch block
    /// </summary>
    /// <param name="httpContext">context</param>
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            await HandleException(httpContext, ex);
        }
    }

    private async Task HandleException(HttpContext httpContext, Exception ex)
    {
        _logger.LogError(
            ex,
            "Unhandled exception. Method={Method}, Path={Path}, RequestId={RequestId}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            httpContext.Request.Headers["x-request-id"]);

        if (httpContext.Response.HasStarted)
        {
            return;
        }

        var statusData = MapStatusCode(ex);

        httpContext.Response.StatusCode = statusData.Item1;
        httpContext.Response.ContentType = "application/json";

        var error = new ProblemDetails
        {
            Status = statusData.Item1,
            Detail = statusData.Item2
        };

        await httpContext.Response.WriteAsJsonAsync(error);
    }

    private static (int, string) MapStatusCode(Exception ex)
        => ex switch
        {
            ValidationException ve => (StatusCodes.Status400BadRequest, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Internal server error")
        };
}