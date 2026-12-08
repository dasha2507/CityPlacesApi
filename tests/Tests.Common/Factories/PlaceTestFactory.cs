using Application.DTOs;
using Domain.Entities;
using Domain.Enums;

namespace Tests.Common.Factories;

public static class PlaceTestFactory
{
    public static Place CreatePlace(
        Guid? id = null,
        string name = "Тестовий парк",
        string description = "Затишне місце для прогулянок",
        string address = "вул. Центральна, 10",
        PlaceCategory category = PlaceCategory.Park,
        double latitude = 50.3290,
        double longitude = 26.5190,
        DateTime? createdAtUtc = null)
    {
        return new Place(
            id: id ?? Guid.NewGuid(),
            name: name,
            description: description,
            address: address,
            category: category,
            latitude: latitude,
            longitude: longitude,
            createdAtUtc: createdAtUtc ?? new DateTime(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc));
    }

    public static CreatePlaceRequest CreateValidRequest(
        string name = "Острозька академія",
        string description = "Історичний корпус університету",
        string address = "вул. Семінарська, 2, Острог",
        PlaceCategory category = PlaceCategory.Museum,
        double latitude = 50.3285,
        double longitude = 26.5162)
    {
        return new CreatePlaceRequest(
            Name: name,
            Description: description,
            Address: address,
            Category: category,
            Latitude: latitude,
            Longitude: longitude);
    }

    public static UpdatePlaceRequest CreateValidUpdateRequest(
        string name = "Оновлена локація",
        string description = "Оновлений опис локації",
        string address = "вул. Нова, 15, Острог",
        PlaceCategory category = PlaceCategory.Cafe,
        double latitude = 50.3300,
        double longitude = 26.5200)
    {
        return new UpdatePlaceRequest(
            Name: name,
            Description: description,
            Address: address,
            Category: category,
            Latitude: latitude,
            Longitude: longitude);
    }
}