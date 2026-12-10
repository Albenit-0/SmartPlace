using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult Handle<T>(ErrorOr<T> result) =>
        result.Match<IActionResult>(
            value => OnSuccess(value),
            errors => ProblemFrom(errors)
        );

    private IActionResult OnSuccess<T>(T value)
    {
        return value switch
        {
            Created created => StatusCode(
                StatusCodes.Status201Created,
                created
            ),

            Success or Updated or Deleted => NoContent(),

            _ => Ok(value)
        };
    }

    private IActionResult ProblemFrom(List<Error> errors)
    {
        if (errors.Count == 0)
            return Problem();

        if (errors.All(e => e.Type == ErrorType.Validation))
        {
            var fields = errors
                .GroupBy(e => e.Code)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(e => e.Description).ToArray()
                );

            return ValidationProblem(
                new ValidationProblemDetails(fields)
                {
                    Title = "Validation failed"
                });
        }

        var first = errors[0];
        var statusCode = StatusCodeFor(first);

        var details = ProblemDetailsFactory.CreateProblemDetails(
            HttpContext,
            statusCode: statusCode,
            title: TitleFor(statusCode),
            detail: first.Description
        );

        details.Extensions["code"] = first.Code;

        return new ObjectResult(details)
        {
            StatusCode = statusCode,
            ContentTypes = { "application/problem+json" }
        };
    }

    private static int StatusCodeFor(Error error)
    {
        return error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Failure => StatusCodes.Status422UnprocessableEntity,
            _ => StatusCodes.Status500InternalServerError
        };
    }

    private static string TitleFor(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "Bad request",
        StatusCodes.Status401Unauthorized => "Unauthorized",
        StatusCodes.Status403Forbidden => "Forbidden",
        StatusCodes.Status404NotFound => "Not found",
        StatusCodes.Status409Conflict => "Conflict",
        StatusCodes.Status422UnprocessableEntity => "Unprocessable request",
        _ => "An unexpected error occurred"
    };
}
