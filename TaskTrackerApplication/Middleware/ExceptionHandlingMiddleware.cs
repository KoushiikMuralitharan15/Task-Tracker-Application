using System.Net;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Domain.Exceptions;

namespace TaskTrackerApplication.Middleware;

public sealed class ExceptionHandlingMiddleware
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        (int statusCode, string title) = exception switch
        {
            ValidationException => ((int)HttpStatusCode.BadRequest, "Validation Error"),
            UnauthorizedException => ((int)HttpStatusCode.Unauthorized, "Unauthorized"),
            NotFoundException => ((int)HttpStatusCode.NotFound, "Not Found"),
            ConflictException => ((int)HttpStatusCode.Conflict, "Conflict"),
            _ => ((int)HttpStatusCode.InternalServerError, "Internal Server Error")
        };

        if (statusCode == (int)HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning("Request {Method} {Path} failed with {StatusCode}: {Message}", context.Request.Method, context.Request.Path, statusCode, exception.Message);
        }

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode == (int)HttpStatusCode.InternalServerError
                ? "An unexpected error occurred."
                : exception.Message,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(problem);
    }
}
