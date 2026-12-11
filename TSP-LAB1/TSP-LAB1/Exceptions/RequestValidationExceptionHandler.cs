using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TSP_LAB1.Exceptions;

public sealed class RequestValidationExceptionHandler
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        IDictionary<string, string[]> errors;

        if (exception is RequestValidationException validationException)
        {
            errors = validationException.Errors;
        }
        else if (exception is BadHttpRequestException badRequest
                 && badRequest.StatusCode == 400)
        {
            errors = new Dictionary<string, string[]>
            {
                ["body"] = new[]
                {
                    "Invalid JSON or incorrect request data."
                }
            };
        }
        else
        {
            return false;
        }

        var problemDetails = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Request validation failed",
            Detail = "One or more validation errors occurred.",
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode =
            StatusCodes.Status400BadRequest;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}