using MercadoMultiverso.Catalog.Application.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MercadoMultiverso.Catalog.Api.ExceptionHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var ( statusCode, title ) = exception switch
        {
            CategoryNotFoundException => (
                StatusCodes.Status404NotFound,
                "Category not found"),

            ArgumentException => (
                StatusCodes.Status400BadRequest,
                "Invalid request"),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal server error")
        };

        if (statusCode >= 500)
        {
            _logger.LogError( exception, "Unhandled exception occurred.");
        }

        else
        {
            _logger.LogWarning( exception, "Request failed with status code {StatusCode}.", statusCode);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode == StatusCodes.Status500InternalServerError
                ? "An unexpected error occurred."
                : exception.Message,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync( problemDetails, cancellationToken);

        return true;
    }
}
