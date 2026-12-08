using Microsoft.AspNetCore.Mvc;

namespace Api.Contracts;

public sealed record CreateCategoryRequest(string Name);

public sealed record PlaceAttributesRequest(
    string? District,
    string? OpeningHours,
    string? WebsiteUrl,
    string? Address);

public sealed record CreatePlaceRequest(
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    PlaceAttributesRequest? Attributes);

public sealed record UpdatePlaceRequest(
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    PlaceAttributesRequest? Attributes);

public sealed class UploadPlaceImageRequest
{
    [FromForm(Name = "file")]
    public IFormFile File { get; init; } = default!;
}