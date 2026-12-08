using Domain.StronglyTypedIds;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Persistence;

public sealed class PlaceIdConverter()
    : ValueConverter<PlaceId, Guid>(id => id.Value, value => new PlaceId(value));

public sealed class CategoryIdConverter()
    : ValueConverter<CategoryId, Guid>(id => id.Value, value => new CategoryId(value));

public sealed class PlaceImageIdConverter()
    : ValueConverter<PlaceImageId, Guid>(id => id.Value, value => new PlaceImageId(value));

public sealed class UtcDateTimeConverter()
    : ValueConverter<DateTime, DateTime>(
        v => EnsureUtc(v),
        v => EnsureUtc(v))
{
    private static DateTime EnsureUtc(DateTime value) =>
        value.Kind == DateTimeKind.Utc
            ? value
            : DateTime.SpecifyKind(value, DateTimeKind.Utc);
}