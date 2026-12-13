using Api.Contracts;
using Api.Errors;
using Application.Categories.Commands;
using Application.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CategoriesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var categories = await sender.Send(new GetAllCategoriesQuery(), cancellationToken);
        return Ok(categories);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateCategoryCommand(request.Name), cancellationToken);

        return result.Match<IActionResult>(
            Right: created => CreatedAtAction(nameof(GetById), new { id = created.Id }, created),
            Left: error => error.ToActionResult());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return ErrorMapping.EmptyIdProblem(nameof(id));
        }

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
}