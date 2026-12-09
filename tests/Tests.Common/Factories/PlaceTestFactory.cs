using Application.Places.Commands;
using Domain.Entities;
using Domain.StronglyTypedIds;
using Domain.ValueObjects;

namespace Tests.Common.Factories;

public static class PlaceTestFactory
{
    public static Category CreateCategory(
        string name = "Історичні пам'ятки",
        DateTime? createdAtUtc = null)
    {
        return Category.New(
            name: name,
            utcNow: createdAtUtc ?? new DateTime(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc));
    }

    public static PlaceAttributes CreateAttributes(
        string? district = "Центр",
        string? openingHours = "09:00 - 18:00",
        string? websiteUrl = "https://example.org",
        string? address = "вул. Академічна, 5, Острог")
    {
        return new PlaceAttributes(
            district: district,
            openingHours: openingHours,
            websiteUrl: websiteUrl,
            address: address);
    }

    public static Place CreatePlace(
        string title = "Острозький замок",
        string description = "Історична пам'ятка та оглядовий майданчик",
        PlaceAttributes? attributes = null,
        IEnumerable<CategoryId>? categoryIds = null,
        DateTime? createdAtUtc = null)
    {
        return Place.New(
            title: title,
            description: description,
            attributes: attributes ?? CreateAttributes(),
            categoryIds: categoryIds,
            utcNow: createdAtUtc ?? new DateTime(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc));
    }

    public static PlaceAttributesInput CreateAttributesInput(
        string? district = "Центр",
        string? openingHours = "09:00 - 18:00",
        string? websiteUrl = "https://example.org",
        string? address = "вул. Семінарська, 2, Острог")
    {
        return new PlaceAttributesInput(
            District: district,
            OpeningHours: openingHours,
            WebsiteUrl: websiteUrl,
            Address: address);
    }

    public static CreatePlaceCommand CreateValidCreateCommand(
        string title = "Острозька академія",
        string description = "Історичний корпус університету",
        IReadOnlyList<Guid>? categoryIds = null,
        PlaceAttributesInput? attributes = null)
    {
        return new CreatePlaceCommand(
            Title: title,
            Description: description,
            CategoryIds: categoryIds ?? [Guid.NewGuid()],
            Attributes: attributes ?? CreateAttributesInput());
    }

    public static UpdatePlaceCommand CreateValidUpdateCommand(
        Guid? id = null,
        string title = "Оновлена локація",
        string description = "Оновлений опис локації",
        IReadOnlyList<Guid>? categoryIds = null,
        PlaceAttributesInput? attributes = null)
    {
        return new UpdatePlaceCommand(
            Id: id ?? Guid.NewGuid(),
            Title: title,
            Description: description,
            CategoryIds: categoryIds ?? [Guid.NewGuid()],
            Attributes: attributes ?? CreateAttributesInput(address: "вул. Нова, 15, Острог"));
    }
}