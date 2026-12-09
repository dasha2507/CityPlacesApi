using Api.Contracts;
using Application.Places.Commands;
using Application.Places.Queries;
using Domain.Errors;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PlacesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var places = await sender.Send(new GetAllPlacesQuery(), cancellationToken);
        return Ok(places);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var option = await sender.Send(new GetPlaceByIdQuery(id), cancellationToken);

        return option.Match<IActionResult>(
            Some: place => Ok(place),
            None: () => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Place not found.",
                Detail = $"Place with id '{id}' was not found."
            }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePlaceRequest request,
        CancellationToken cancellationToken)
    {
        var attrs = request.Attributes is null
            ? null
            : new PlaceAttributesInput(
                request.Attributes.District,
                request.Attributes.OpeningHours,
                request.Attributes.WebsiteUrl,
                request.Attributes.Address);

        var command = new CreatePlaceCommand(
            request.Title,
            request.Description,
            request.CategoryIds,
            attrs);

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            Right: created => CreatedAtAction(nameof(GetById), new { id = created.Id }, created),
            Left: error => MapPlaceError(error));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdatePlaceRequest request,
        CancellationToken cancellationToken)
    {
        var attrs = request.Attributes is null
            ? null
            : new PlaceAttributesInput(
                request.Attributes.District,
                request.Attributes.OpeningHours,
                request.Attributes.WebsiteUrl,
                request.Attributes.Address);

        var command = new UpdatePlaceCommand(
            id,
            request.Title,
            request.Description,
            request.CategoryIds,
            attrs);

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            Right: updated => Ok(updated),
            Left: error => MapPlaceError(error));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeletePlaceCommand(id), cancellationToken);

        return result.Match<IActionResult>(
            Right: _ => NoContent(),
            Left: error => MapPlaceError(error));
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImage(
        Guid id,
        [FromForm] UploadPlaceImageRequest request,
        CancellationToken cancellationToken)
    {
        if (request?.File is null)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "File is required.",
                Detail = "Multipart form field 'file' is missing."
            });
        }

        await using var stream = request.File.OpenReadStream();
        var command = new UploadPlaceImageCommand(id, request.File.FileName, stream);
        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            Right: uploaded => StatusCode(StatusCodes.Status201Created, uploaded),
            Left: error => MapPlaceError(error));
    }

    private IActionResult MapPlaceError(PlaceError error) =>
        error switch
        {
            PlaceError.AlreadyExists => Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Place already exists.",
                Detail = error.Message
            }),
            PlaceError.NotFound => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Place not found.",
                Detail = error.Message
            }),
            PlaceError.CategoriesNotFound => BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Referenced categories not found.",
                Detail = error.Message
            }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Unhandled place error.",
                Detail = error.Message
            })
        };
}