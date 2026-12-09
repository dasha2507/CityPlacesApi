using Domain.Entities;
using Domain.StronglyTypedIds;
using Tests.Common.Factories;

namespace Tests.Data.Seed;

public static class PlaceSeedData
{
    public static IReadOnlyList<Category> GetSampleCategories() =>
    [
        PlaceTestFactory.CreateCategory("Парки та сквери"),
        PlaceTestFactory.CreateCategory("Кав'ярні та заклади"),
        PlaceTestFactory.CreateCategory("Музеї та культури")
    ];

    public static IReadOnlyList<Place> GetSamplePlaces(IEnumerable<CategoryId>? categoryIds = null)
    {
        var ids = categoryIds?.ToArray() ?? [];

        return
        [
            PlaceTestFactory.CreatePlace(
                title: "Міський парк",
                description: "Парк відпочинку з алеями",
                attributes: PlaceTestFactory.CreateAttributes(
                    district: "Центр",
                    openingHours: "06:00 - 23:00",
                    websiteUrl: null,
                    address: "вул. Паркова, 1"),
                categoryIds: ids.Length > 0 ? [ids[0]] : null),

            PlaceTestFactory.CreatePlace(
                title: "Кав'ярня біля площі",
                description: "Кава та десерти",
                attributes: PlaceTestFactory.CreateAttributes(
                    district: "Центр",
                    openingHours: "08:00 - 22:00",
                    websiteUrl: "https://example.cafe",
                    address: "пл. Свободи, 3"),
                categoryIds: ids.Length > 1 ? [ids[1]] : null),

            PlaceTestFactory.CreatePlace(
                title: "Краєзнавчий музей",
                description: "Експозиції історії краю",
                attributes: PlaceTestFactory.CreateAttributes(
                    district: "Історичний центр",
                    openingHours: "10:00 - 18:00",
                    websiteUrl: "https://example.museum",
                    address: "вул. Музейна, 7"),
                categoryIds: ids.Length > 2 ? [ids[2]] : null)
        ];
    }
}