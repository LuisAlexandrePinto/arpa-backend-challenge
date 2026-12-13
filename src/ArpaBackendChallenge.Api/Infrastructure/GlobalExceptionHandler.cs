using System.Text.Json;
using ArpaBackendChallenge.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ArpaBackendChallenge.Api.Infrastructure;

// Centralizes exception handling and maps errors to standardized ProblemDetails JSON responses.
public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // Group FluentValidation errors by property name and return HTTP 400 ValidationProblemDetails.
        if(exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    x => x.Key,
                    x => x.Select(y => y.ErrorMessage).ToArray()
                );
            
            var validationProblem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation failed",
                Detail = "One or more validation errors occurred",
                Instance = httpContext.Request.Path
            };
            
              httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
              await httpContext.Response.WriteAsJsonAsync(validationProblem, cancellationToken);
              return true;              
        }
        
        // Map domain, conflict, not-found, and JSON parsing exceptions to their corresponding HTTP status codes.
        var (statusCode, title, detail) = exception switch
        {
            NotFoundException notFound => (
                StatusCodes.Status404NotFound,
                "Resource not found",
                notFound.Message),
            ConflictException conflict => (
                StatusCodes.Status409Conflict,
                "Conflict",
                conflict.Message
            ),
            DomainException domain => (
                StatusCodes.Status400BadRequest,
                "Business rule violation",
                domain.Message
            ),
            JsonException or BadHttpRequestException => (
                StatusCodes.Status400BadRequest,
                "Invalid request payload",
                "The JSON payload is malformed or contains unknown/read-only properties"
            ),
            _=> (
                StatusCodes.Status500InternalServerError,
                "Internal server error",
                "An unexpected error occurred."
            )
        };

        // Log unexpected server errors while avoiding noise from expected 4xx client responses.
        if(statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception occurred.");
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
