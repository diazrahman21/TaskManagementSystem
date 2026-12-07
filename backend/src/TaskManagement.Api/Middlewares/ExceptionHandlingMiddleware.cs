using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common.Exceptions;
using ValidationException = TaskManagement.Application.Common.Exceptions.ValidationException;

namespace TaskManagement.Api.Middlewares;

/// <summary>
/// Mengubah exception domain menjadi problem+json (RFC 7807) dengan status code yang sesuai.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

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

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(exception, "Respons sudah dimulai, exception tidak dapat dipetakan ke ProblemDetails.");
            return;
        }

        var (statusCode, title, type) = exception switch
        {
            NotFoundException => (
                StatusCodes.Status404NotFound,
                "Data tidak ditemukan",
                "https://tools.ietf.org/html/rfc7231#section-6.5.4"),
            ConflictException => (
                StatusCodes.Status409Conflict,
                "Konflik data",
                "https://tools.ietf.org/html/rfc7231#section-6.5.8"),
            Application.Common.Exceptions.ValidationException => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                "https://tools.ietf.org/html/rfc7231#section-6.5.1"),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Terjadi kesalahan pada server",
                "https://tools.ietf.org/html/rfc7231#section-6.6.1")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception pada {Method} {Path}",
                context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning(exception, "Request gagal dengan status {StatusCode} pada {Method} {Path}",
                statusCode, context.Request.Method, context.Request.Path);
        }

        var problem = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = statusCode,
            Detail = statusCode == StatusCodes.Status500InternalServerError
                ? "Silakan coba lagi atau hubungi administrator."
                : exception.Message,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = context.TraceIdentifier;

        if (exception is Application.Common.Exceptions.ValidationException validationException)
        {
            problem.Extensions["errors"] = validationException.Errors;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
    }
}
