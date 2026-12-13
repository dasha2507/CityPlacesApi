using Application.Abstractions;
using Domain.Entities;
using Domain.Errors;
using Domain.StronglyTypedIds;
using Infrastructure.Persistence;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class CategoryRepository(CityPlacesDbContext dbContext) : ICategoryRepository
{
    public async Task<Option<Category>> GetByIdAsync(
        CategoryId id,
        CancellationToken cancellationToken = default)
    {
        var category = await dbContext.Categories
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return category is null
            ? Option<Category>.None
            : Prelude.Some(category);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default) =>
        dbContext.Categories.AnyAsync(x => x.Name == name, cancellationToken);

    public Task AddAsync(Category category, CancellationToken cancellationToken = default) =>
        dbContext.Categories.AddAsync(category, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}

public sealed class CategoryQueries(CityPlacesDbContext dbContext) : ICategoryQueries
{
    public async Task<Option<CategoryReadModel>> GetByIdAsync(
        CategoryId id,
        CancellationToken cancellationToken = default)
    {
        var item = await dbContext.Categories
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CategoryReadModel(x.Id.Value, x.Name, x.CreatedAtUtc, x.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken);

        return item is null
            ? Option<CategoryReadModel>.None
            : Prelude.Some(item);
    }

    public async Task<IReadOnlyList<CategoryReadModel>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        await dbContext.Categories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new CategoryReadModel(x.Id.Value, x.Name, x.CreatedAtUtc, x.UpdatedAtUtc))
            .ToListAsync(cancellationToken);
}

public sealed class PlaceRepository(CityPlacesDbContext dbContext) : IPlaceRepository
{
    public async Task<Option<Place>> GetByIdAsync(
        PlaceId id,
        CancellationToken cancellationToken = default)
    {
        var place = await dbContext.Places
            .Include(x => x.PlaceCategories)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return place is null
            ? Option<Place>.None
            : Prelude.Some(place);
    }

    public Task<bool> ExistsByTitleAsync(
        string title,
        PlaceId? excludeId = null,
        CancellationToken cancellationToken = default) =>
        dbContext.Places.AnyAsync(
            x => x.Title == title && (!excludeId.HasValue || x.Id != excludeId.Value),
            cancellationToken);

    public async Task<IReadOnlyCollection<CategoryId>> GetExistingCategoryIdsAsync(
        IEnumerable<CategoryId> categoryIds,
        CancellationToken cancellationToken = default)
    {
        var idList = categoryIds.Distinct().ToList();
        if (idList.Count == 0)
            return [];

        return await dbContext.Categories
            .AsNoTracking()
            .Where(x => idList.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public Task AddAsync(Place place, CancellationToken cancellationToken = default) =>
        dbContext.Places.AddAsync(place, cancellationToken).AsTask();

    public Task DeleteAsync(Place place, CancellationToken cancellationToken = default)
    {
        dbContext.Places.Remove(place);
        return Task.CompletedTask;
    }

    public async Task<Either<PlaceError, T>> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<Either<PlaceError, T>>> action,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await action(cancellationToken);

            if (result.IsRight)
            {
                await transaction.CommitAsync(cancellationToken);
            }
            else
            {
                await transaction.RollbackAsync(cancellationToken);
            }

            return result;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Prelude.Left<PlaceError, T>(
                new PlaceError.Unhandled($"Transaction failed: {ex.Message}", ex));
        }
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}

public sealed class PlaceQueries(CityPlacesDbContext dbContext) : IPlaceQueries
{
    public async Task<IReadOnlyList<PlaceListItemReadModel>> GetAllAsync(
        Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Place> query = dbContext.Places.AsNoTracking();

        if (categoryId is { } filterId && filterId != Guid.Empty)
        {
            var category = new CategoryId(filterId);
            query = query.Where(place => place.PlaceCategories.Any(link => link.CategoryId == category));
        }

        var places = await query
            .Include(x => x.PlaceCategories)
                .ThenInclude(pc => pc.Category)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return places.Select(p => new PlaceListItemReadModel(
            p.Id.Value,
            p.Title,
            p.Description,
            p.CreatedAtUtc,
            p.UpdatedAtUtc,
            new PlaceAttributesReadModel(
                p.Attributes.District,
                p.Attributes.OpeningHours,
                p.Attributes.WebsiteUrl,
                p.Attributes.Address),
            p.PlaceCategories
                .Select(pc => new PlaceCategorySummaryReadModel(
                    pc.CategoryId.Value,
                    pc.Category?.Name ?? string.Empty))
                .ToList()))
            .ToList();
    }

    public async Task<Option<PlaceDetailReadModel>> GetByIdAsync(
        PlaceId id,
        CancellationToken cancellationToken = default)
    {
        var place = await dbContext.Places
            .AsNoTracking()
            .Include(x => x.PlaceCategories)
                .ThenInclude(pc => pc.Category)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (place is null)
            return Option<PlaceDetailReadModel>.None;

        var dto = new PlaceDetailReadModel(
            place.Id.Value,
            place.Title,
            place.Description,
            place.CreatedAtUtc,
            place.UpdatedAtUtc,
            new PlaceAttributesReadModel(
                place.Attributes.District,
                place.Attributes.OpeningHours,
                place.Attributes.WebsiteUrl,
                place.Attributes.Address),
            place.PlaceCategories
                .Select(pc => new PlaceCategorySummaryReadModel(
                    pc.CategoryId.Value,
                    pc.Category?.Name ?? string.Empty))
                .ToList(),
            place.Images
                .Select(img => new PlaceImageSummaryReadModel(
                    img.Id.Value,
                    img.OriginalName,
                    $"{place.Id.Value}/{img.Id.Value}{Path.GetExtension(img.OriginalName)}",
                    img.CreatedAtUtc))
                .ToList());

        return Prelude.Some(dto);
    }
}