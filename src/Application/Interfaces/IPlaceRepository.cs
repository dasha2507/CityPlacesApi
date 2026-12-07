using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces;

public interface IPlaceRepository
{
    Task<IReadOnlyList<Place>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Place>> GetByCategoryAsync(PlaceCategory category, CancellationToken cancellationToken = default);
    Task<Place?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Place place, CancellationToken cancellationToken = default);
    Task UpdateAsync(Place place, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}