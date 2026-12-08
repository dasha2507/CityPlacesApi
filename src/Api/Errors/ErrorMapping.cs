using Domain.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Api.Errors;

public static class ErrorMapping
{
    public static IActionResult ToActionResult(this PlaceError error) =>
        error switch
        {
            PlaceError.AlreadyExists => Problem(
                StatusCodes.Status409Conflict,
                "Place already exists.",
                error.Message),
            PlaceError.NotFound => Problem(
                StatusCodes.Status404NotFound,
                "Place not found.",
                error.Message),
            PlaceError.CategoriesNotFound => Problem(
                StatusCodes.Status404NotFound,
                "Referenced categories not found.",
                error.Message),
            PlaceError.Unhandled => Problem(
                StatusCodes.Status500InternalServerError,
                "Unhandled place error.",
                error.Message),
            _ => Problem(
                StatusCodes.Status500InternalServerError,
                "Unhandled place error.",
                error.Message)
        };

    public static IActionResult ToActionResult(this CategoryError error) =>
        error switch
        {
            CategoryError.AlreadyExists => Problem(
                StatusCodes.Status409Conflict,
                "Category already exists.",
                error.Message),
            CategoryError.NotFound => Problem(
                StatusCodes.Status404NotFound,
                "Category not found.",
                error.Message),
            CategoryError.Unhandled => Problem(
                StatusCodes.Status500InternalServerError,
                "Unhandled category error.",
                error.Message),
            _ => Problem(
                StatusCodes.Status500InternalServerError,
                "Unhandled category error.",
                error.Message)
        };

    public static IActionResult EmptyIdProblem(string parameterName) =>
        Problem(
            StatusCodes.Status400BadRequest,
            "One or more validation errors occurred.",
            $"'{parameterName}' must not be an empty GUID.",
            new Dictionary<string, string[]>
            {
                [parameterName] = ["Id must not be empty."]
            });

    private static IActionResult Problem(
        int status,
        string title,
        string detail,
        IDictionary<string, string[]>? errors = null)
    {
        if (errors is not null)
        {
            return new BadRequestObjectResult(new ValidationProblemDetails(errors)
            {
                Status = status,
                Title = title,
                Detail = detail
            });
        }

        return new ObjectResult(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail
        })
        {
            StatusCode = status
        };
    }
}
