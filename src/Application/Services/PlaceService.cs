using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public sealed class PlaceService : IPlaceService
{
    private readonly IPlaceRepository _placeRepository;

    public PlaceService(IPlaceRepository placeRepository)
    {
        _placeRepository = placeRepository ?? throw new ArgumentNullException(nameof(placeRepository));
    }

    public async Task<IReadOnlyList<PlaceDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var places = await _placeRepository.GetAllAsync(cancellationToken);
        return places.Select(MapToDto).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<PlaceDto>> GetByCategoryAsync(
        PlaceCategory category,
        CancellationToken cancellationToken = default)
    {
        var places = await _placeRepository.GetByCategoryAsync(category, cancellationToken);
        return places.Select(MapToDto).ToList().AsReadOnly();
    }

    public async Task<PlaceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return null;

        var place = await _placeRepository.GetByIdAsync(id, cancellationToken);
        return place is null ? null : MapToDto(place);
    }

    public async Task<PlaceDto> CreateAsync(
        CreatePlaceRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var place = new Place(
            id: Guid.NewGuid(),
            name: request.Name,
            description: request.Description,
            address: request.Address,
            category: request.Category,
            latitude: request.Latitude,
            longitude: request.Longitude,
            createdAtUtc: DateTime.UtcNow);

        await _placeRepository.AddAsync(place, cancellationToken);
        return MapToDto(place);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdatePlaceRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (id == Guid.Empty)
            return false;

        var existingPlace = await _placeRepository.GetByIdAsync(id, cancellationToken);
        if (existingPlace is null)
            return false;

        existingPlace.UpdateDetails(
            name: request.Name,
            description: request.Description,
            address: request.Address,
            category: request.Category,
            latitude: request.Latitude,
            longitude: request.Longitude);

        await _placeRepository.UpdateAsync(existingPlace, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
            return false;

        var existingPlace = await _placeRepository.GetByIdAsync(id, cancellationToken);
        if (existingPlace is null)
            return false;

        await _placeRepository.DeleteAsync(id, cancellationToken);
        return true;
    }

    private static PlaceDto MapToDto(Place place) => new(
        Id: place.Id,
        Name: place.Name,
        Description: place.Description,
        Address: place.Address,
        Category: place.Category,
        Latitude: place.Latitude,
        Longitude: place.Longitude,
        CreatedAtUtc: place.CreatedAtUtc
    );
}