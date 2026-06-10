using System.Net;
using System.Text.Json;
using AppointmentScheduler.Application.Common.Exceptions;

namespace AppointmentScheduler.WebAPI.Middleware;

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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Path}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            ValidationException ve => new ErrorResponse(
                (int)HttpStatusCode.BadRequest, "Validation failed", ve.Errors),
            NotFoundException nfe => new ErrorResponse(
                (int)HttpStatusCode.NotFound, nfe.Message),
            ForbiddenAccessException fae => new ErrorResponse(
                (int)HttpStatusCode.Forbidden, fae.Message),
            ConflictException ce => new ErrorResponse(
                (int)HttpStatusCode.Conflict, ce.Message),
            _ => new ErrorResponse(
                (int)HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}

public record ErrorResponse(int StatusCode, string Message, object? Errors = null);
