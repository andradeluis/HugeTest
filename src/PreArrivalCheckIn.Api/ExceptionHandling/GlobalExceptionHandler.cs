using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PreArrivalCheckIn.Domain.Exceptions;

namespace PreArrivalCheckIn.Api.ExceptionHandling;

internal sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var mapped = Map(exception);
        if (mapped is null)
            return false;

        var (status, title, detail) = mapped.Value;
        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            }
        });
    }

    private static (int Status, string Title, string Detail)? Map(Exception exception) => exception switch
    {
        ValidationException validation => (
            StatusCodes.Status400BadRequest,
            "Validation failed",
            validation.Errors.FirstOrDefault()?.ErrorMessage ?? validation.Message),
        NotFoundException notFound => (
            StatusCodes.Status404NotFound,
            "Not Found",
            notFound.Message),
        ConflictException conflict => (
            StatusCodes.Status409Conflict,
            "Conflict",
            conflict.Message),
        _ => null
    };
}
