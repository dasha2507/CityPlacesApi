using Domain.StronglyTypedIds;
using Domain.ValueObjects;

namespace Domain.Entities;

public sealed class Place
{
    private readonly List<PlaceCategory> _placeCategories = [];
    private readonly List<PlaceImage> _images = [];

    private Place()
    {
    }

    private Place(
        PlaceId id,
        string title,
        string description,
        PlaceAttributes attributes,
        DateTime createdAtUtc,
        DateTime? updatedAtUtc)
    {
        Id = id;
        Title = title;
        Description = description;
        Attributes = attributes;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    public PlaceId Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }
    public PlaceAttributes Attributes { get; private set; } = PlaceAttributes.Empty();

    public IReadOnlyCollection<PlaceCategory> PlaceCategories => _placeCategories.AsReadOnly();
    public IReadOnlyCollection<PlaceImage> Images => _images.AsReadOnly();

    public static Place New(
        string title,
        string description,
        PlaceAttributes? attributes = null,
        IEnumerable<CategoryId>? categoryIds = null,
        DateTime? utcNow = null)
    {
        var normalizedTitle = ValidateAndNormalizeTitle(title);
        var normalizedDescription = ValidateAndNormalizeDescription(description);
        var now = EnsureUtc(utcNow ?? DateTime.UtcNow);

        var place = new Place(
            PlaceId.New(),
            normalizedTitle,
            normalizedDescription,
            attributes ?? PlaceAttributes.Empty(),
            now,
            null);

        if (categoryIds is not null)
        {
            foreach (var categoryId in categoryIds.Where(id => !id.IsEmpty).Distinct())
            {
                place._placeCategories.Add(PlaceCategory.New(place.Id, categoryId, now));
            }
        }

        return place;
    }

    public void UpdateDetails(
        string title,
        string description,
        PlaceAttributes? attributes = null,
        DateTime? utcNow = null)
    {
        var normalizedTitle = ValidateAndNormalizeTitle(title);
        var normalizedDescription = ValidateAndNormalizeDescription(description);
        var now = EnsureUtc(utcNow ?? DateTime.UtcNow);

        Title = normalizedTitle;
        Description = normalizedDescription;
        Attributes = attributes ?? PlaceAttributes.Empty();
        UpdatedAtUtc = now;
    }

    public void SyncCategories(IEnumerable<CategoryId> targetCategoryIds, DateTime? utcNow = null)
    {
        var now = EnsureUtc(utcNow ?? DateTime.UtcNow);
        var targetSet = targetCategoryIds.Where(id => !id.IsEmpty).ToHashSet();

        _placeCategories.RemoveAll(link => !targetSet.Contains(link.CategoryId));

        var existingSet = _placeCategories.Select(link => link.CategoryId).ToHashSet();
        foreach (var categoryId in targetSet)
        {
            if (!existingSet.Contains(categoryId))
            {
                _placeCategories.Add(PlaceCategory.New(Id, categoryId, now));
            }
        }

        UpdatedAtUtc = now;
    }

    public PlaceImage AddImage(string originalName, DateTime? utcNow = null)
    {
        var now = EnsureUtc(utcNow ?? DateTime.UtcNow);
        var image = PlaceImage.New(Id, originalName, now);
        _images.Add(image);
        UpdatedAtUtc = now;
        return image;
    }

    private static string ValidateAndNormalizeTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        var trimmed = title.Trim();
        if (trimmed.Length is < 3 or > 255)
            throw new ArgumentException("Title must be between 3 and 255 characters.", nameof(title));

        return trimmed;
    }

    private static string ValidateAndNormalizeDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));

        var trimmed = description.Trim();
        if (trimmed.Length is < 3 or > 500)
            throw new ArgumentException("Description must be between 3 and 500 characters.", nameof(description));

        return trimmed;
    }

    private static DateTime EnsureUtc(DateTime dateTime) =>
        dateTime.Kind == DateTimeKind.Utc
            ? dateTime
            : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
}