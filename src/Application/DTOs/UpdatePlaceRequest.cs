using Domain.Enums;

namespace Application.DTOs;

public sealed record UpdatePlaceRequest(
    string Name,
    string Description,
    string Address,
    PlaceCategory Category,
    double Latitude,
    double Longitude
);