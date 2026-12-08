using Domain.Entities;
using Domain.Enums;
using Tests.Common.Factories;

namespace Tests.Data.Seed;

public static class PlaceSeedData
{
    public static IReadOnlyList<Place> GetSamplePlaces() =>
    [
        PlaceTestFactory.CreatePlace(
            id: Guid.Parse("11111111-1111-1111-1111-111111111111"),
            name: "Міський парк",
            description: "Парк відпочинку з алеями",
            address: "вул. Паркова, 1",
            category: PlaceCategory.Park,
            latitude: 50.3250,
            longitude: 26.5150),

        PlaceTestFactory.CreatePlace(
            id: Guid.Parse("22222222-2222-2222-2222-222222222222"),
            name: "Кав'ярня біля площі",
            description: "Кава та десерти",
            address: "пл. Свободи, 3",
            category: PlaceCategory.Cafe,
            latitude: 50.3270,
            longitude: 26.5170),

        PlaceTestFactory.CreatePlace(
            id: Guid.Parse("33333333-3333-3333-3333-333333333333"),
            name: "Краєзнавчий музей",
            description: "Експозиції історії краю",
            address: "вул. Музейна, 7",
            category: PlaceCategory.Museum,
            latitude: 50.3295,
            longitude: 26.5185)
    ];
}