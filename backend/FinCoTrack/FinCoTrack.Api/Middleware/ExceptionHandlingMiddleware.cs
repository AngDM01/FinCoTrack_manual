using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace FinCoTrack.Api.Middleware;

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
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An unhandled exception occurred");

        context.Response.ContentType = "application/json";

        var response = new ProblemDetails
        {
            Instance = context.Request.Path
        };

        switch (exception)
        {
            case RetryLimitExceededException retryException:
                response.Status = StatusCodes.Status503ServiceUnavailable;
                response.Title = "Database Connection Error";
                response.Detail = "The database service is temporarily unavailable. Please try again later.";
                _logger.LogError("Database retry limit exceeded. Inner exception: {Message}", retryException.InnerException?.Message);
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                break;

            case NpgsqlException npgsqlException:
                response.Status = StatusCodes.Status503ServiceUnavailable;
                response.Title = "Database Connection Error";
                response.Detail = "Cannot connect to the database. The service is temporarily unavailable.";
                _logger.LogError("PostgreSQL connection error: {Message}", npgsqlException.Message);
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                break;

            case InvalidOperationException invalidOpException when invalidOpException.Message.Contains("database"):
                response.Status = StatusCodes.Status503ServiceUnavailable;
                response.Title = "Database Error";
                response.Detail = "A database operation failed. Please try again later.";
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                break;

            case ArgumentException argException:
                response.Status = StatusCodes.Status400BadRequest;
                response.Title = "Invalid Request";
                response.Detail = argException.Message;
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                break;

            default:
                response.Status = StatusCodes.Status500InternalServerError;
                response.Title = "Internal Server Error";
                response.Detail = "An internal server error occurred. Please try again later.";
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                break;
        }

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var json = JsonSerializer.Serialize(response, options);

        return context.Response.WriteAsync(json);
    }
}

public class ProblemDetails
{
    public string? Title { get; set; }
    public int Status { get; set; }
    public string? Detail { get; set; }
    public string? Instance { get; set; }
}
