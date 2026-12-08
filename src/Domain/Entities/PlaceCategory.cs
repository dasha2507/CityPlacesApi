using Domain.StronglyTypedIds;

namespace Domain.Entities;

public sealed class PlaceCategory
{
    private PlaceCategory()
    {
    }

    private PlaceCategory(PlaceId placeId, CategoryId categoryId, DateTime createdAtUtc)
    {
        PlaceId = placeId;
        CategoryId = categoryId;
        CreatedAtUtc = createdAtUtc;
    }

    public PlaceId PlaceId { get; private set; }
    public CategoryId CategoryId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public Place? Place { get; private set; }
    public Category? Category { get; private set; }

    public static PlaceCategory New(PlaceId placeId, CategoryId categoryId, DateTime? utcNow = null)
    {
        if (placeId.IsEmpty)
            throw new ArgumentException("PlaceId cannot be empty.", nameof(placeId));

        if (categoryId.IsEmpty)
            throw new ArgumentException("CategoryId cannot be empty.", nameof(categoryId));

        var now = EnsureUtc(utcNow ?? DateTime.UtcNow);
        return new PlaceCategory(placeId, categoryId, now);
    }

    private static DateTime EnsureUtc(DateTime dateTime) =>
        dateTime.Kind == DateTimeKind.Utc
            ? dateTime
            : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
}