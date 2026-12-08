using Domain.StronglyTypedIds;

namespace Domain.Entities;

public sealed class PlaceImage
{
    private PlaceImage()
    {
    }

    private PlaceImage(
        PlaceImageId id,
        PlaceId placeId,
        string originalName,
        DateTime createdAtUtc)
    {
        Id = id;
        PlaceId = placeId;
        OriginalName = originalName;
        CreatedAtUtc = createdAtUtc;
    }

    public PlaceImageId Id { get; private set; }
    public PlaceId PlaceId { get; private set; }
    public string OriginalName { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public Place? Place { get; private set; }

    public static PlaceImage New(PlaceId placeId, string originalName, DateTime? utcNow = null)
    {
        if (placeId.IsEmpty)
            throw new ArgumentException("PlaceId cannot be empty.", nameof(placeId));

        if (string.IsNullOrWhiteSpace(originalName))
            throw new ArgumentException("Original file name is required.", nameof(originalName));

        var now = EnsureUtc(utcNow ?? DateTime.UtcNow);
        return new PlaceImage(PlaceImageId.New(), placeId, originalName.Trim(), now);
    }

    private static DateTime EnsureUtc(DateTime dateTime) =>
        dateTime.Kind == DateTimeKind.Utc
            ? dateTime
            : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
}