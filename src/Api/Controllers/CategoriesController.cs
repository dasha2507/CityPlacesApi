using Api.Contracts;
using Application.Abstractions;
using Application.Categories.Commands;
using Application.Categories.Queries;
using Domain.Errors;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CategoriesController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateCategoryCommand(request.Name), cancellationToken);

        return result.Match<IActionResult>(
            Right: created => CreatedAtAction(nameof(GetById), new { id = created.Id }, created),
            Left: error => MapCategoryError(error));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var option = await sender.Send(new GetCategoryByIdQuery(id), cancellationToken);

        return option.Match<IActionResult>(
            Some: item => Ok(item),
            None: () => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Category not found.",
                Detail = $"Category with id '{id}' was not found."
            }));
    }

    private IActionResult MapCategoryError(CategoryError error) =>
        error switch
        {
            CategoryError.AlreadyExists => Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Category already exists.",
                Detail = error.Message
            }),
            CategoryError.NotFound => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Category not found.",
                Detail = error.Message
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Unhandled category error.",
                Detail = error.Message
            })
        };
}