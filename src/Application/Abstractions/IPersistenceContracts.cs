using Domain.Entities;
using Domain.Errors;
using Domain.StronglyTypedIds;
using LanguageExt;

namespace Application.Abstractions;

public interface ICategoryRepository
{
    Task<Option<Category>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task AddAsync(Category category, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ICategoryQueries
{
    Task<Option<CategoryReadModel>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoryReadModel>> GetAllAsync(CancellationToken cancellationToken = default);
}

public interface IPlaceRepository
{
    Task<Option<Place>> GetByIdAsync(PlaceId id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByTitleAsync(string title, PlaceId? excludeId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoryId>> GetExistingCategoryIdsAsync(
        IEnumerable<CategoryId> categoryIds,
        CancellationToken cancellationToken = default);
    Task AddAsync(Place place, CancellationToken cancellationToken = default);
    Task DeleteAsync(Place place, CancellationToken cancellationToken = default);
    Task<Either<PlaceError, T>> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<Either<PlaceError, T>>> action,
        CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IPlaceQueries
{
    Task<IReadOnlyList<PlaceListItemReadModel>> GetAllAsync(
        Guid? categoryId = null,
        CancellationToken cancellationToken = default);
    Task<Option<PlaceDetailReadModel>> GetByIdAsync(PlaceId id, CancellationToken cancellationToken = default);
}

public interface IEmailSendingService
{
    Task SendPlaceCreatedNotificationAsync(
        PlaceId placeId,
        string title,
        CancellationToken cancellationToken = default);
}

public interface IFileStorage
{
    Task<string> SavePlaceImageAsync(
        PlaceId placeId,
        PlaceImageId attachmentId,
        string extension,
        Stream content,
        CancellationToken cancellationToken = default);
}

public sealed record CategoryReadModel(
    Guid Id,
    string Name,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record PlaceCategorySummaryReadModel(
    Guid Id,
    string Name);

public sealed record PlaceImageSummaryReadModel(
    Guid Id,
    string OriginalName,
    string StoragePath,
    DateTime CreatedAtUtc);

public sealed record PlaceAttributesReadModel(
    string? District,
    string? OpeningHours,
    string? WebsiteUrl,
    string? Address);

public sealed record PlaceListItemReadModel(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    PlaceAttributesReadModel Attributes,
    IReadOnlyList<PlaceCategorySummaryReadModel> Categories);

public sealed record PlaceDetailReadModel(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    PlaceAttributesReadModel Attributes,
    IReadOnlyList<PlaceCategorySummaryReadModel> Categories,
    IReadOnlyList<PlaceImageSummaryReadModel> Images);