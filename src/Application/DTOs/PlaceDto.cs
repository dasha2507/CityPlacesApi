using Domain.Enums;

namespace Application.DTOs;

public sealed record PlaceDto(
    Guid Id,
    string Name,
    string Description,
    string Address,
    PlaceCategory Category,
    double Latitude,
    double Longitude,
    DateTime CreatedAtUtc
);