using Application.DTOs;
using Application.Services;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PlacesController : ControllerBase
{
    private readonly IPlaceService _placeService;

    public PlacesController(IPlaceService placeService)
    {
        _placeService = placeService ?? throw new ArgumentNullException(nameof(placeService));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PlaceDto>>> GetAll(
        [FromQuery] PlaceCategory? category,
        CancellationToken cancellationToken)
    {
        if (category.HasValue)
        {
            var filtered = await _placeService.GetByCategoryAsync(category.Value, cancellationToken);
            return Ok(filtered);
        }

        var places = await _placeService.GetAllAsync(cancellationToken);
        return Ok(places);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PlaceDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var place = await _placeService.GetByIdAsync(id, cancellationToken);
        if (place is null)
            return NotFound($"Локацію з Id '{id}' не знайдено.");

        return Ok(place);
    }

    [HttpPost]
    public async Task<ActionResult<PlaceDto>> Create(
        [FromBody] CreatePlaceRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var created = await _placeService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdatePlaceRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _placeService.UpdateAsync(id, request, cancellationToken);
            if (!updated)
                return NotFound($"Локацію з Id '{id}' не знайдено.");

            return NoContent();
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _placeService.DeleteAsync(id, cancellationToken);
        if (!deleted)
            return NotFound($"Локацію з Id '{id}' не знайдено.");

        return NoContent();
    }
}