using Application.DTOs;
using Domain.Enums;

namespace Application.Services;

public interface IPlaceService
{
    Task<IReadOnlyList<PlaceDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlaceDto>> GetByCategoryAsync(PlaceCategory category, CancellationToken cancellationToken = default);
    Task<PlaceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PlaceDto> CreateAsync(CreatePlaceRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdatePlaceRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}