using System.Net;
using System.Text.Json;
using TeacherStudentAPI.Api.Common;

namespace TeacherStudentAPI.Api.Common.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
        catch (UnauthorizedAccessException ex)
        {
            // Bad login credentials, or explicit auth failures thrown from services
            _logger.LogWarning(ex, "Unauthorized access attempt: {Message}", ex.Message);
            await WriteResponseAsync(context, HttpStatusCode.Unauthorized, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            // Business rule violations (duplicate email, invalid FK, duplicate enrollment, etc.)
            _logger.LogWarning(ex, "Business rule violation: {Message}", ex.Message);
            await WriteResponseAsync(context, HttpStatusCode.Conflict, ex.Message);
        }
        catch (Exception ex)
        {
            // Anything unexpected — log full details, but never leak internals to the client
            _logger.LogError(ex, "Unhandled exception occurred");
            await WriteResponseAsync(context, HttpStatusCode.InternalServerError,
                "An unexpected error occurred. Please try again later.");
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, HttpStatusCode statusCode, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse<string>.FailureResponse(message);
        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}
