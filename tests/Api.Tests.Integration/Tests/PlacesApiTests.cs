using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.Abstractions;
using Domain.StronglyTypedIds;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Common.Infrastructure;

namespace Api.Tests.Integration.Tests;

public sealed class PlacesApiTests(CityPlacesWebApplicationFactory factory)
    : IntegrationTestBase(factory), IClassFixture<CityPlacesWebApplicationFactory>
{
    [Fact]
    public async Task CreateCategory_ReturnsCreated_AndPersistsRow()
    {
        var name = UniqueName("Категорія");

        var response = await Client.PostAsJsonAsync("/api/categories", new { name });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var category = await response.Content.ReadFromJsonAsync<CategoryReadModel>();
        Assert.NotNull(category);
        Assert.Equal(name, category.Name);

        var persisted = await DbContext.Categories.SingleOrDefaultAsync(x => x.Id == new CategoryId(category.Id));
        Assert.NotNull(persisted);
        Assert.Equal(name, persisted.Name);
    }

    [Fact]
    public async Task CreateCategory_WithDuplicateName_ReturnsConflict()
    {
        var name = UniqueName("Дубль");
        var first = await Client.PostAsJsonAsync("/api/categories", new { name });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await Client.PostAsJsonAsync("/api/categories", new { name });

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task CreateCategory_WithInvalidName_ReturnsBadRequest()
    {
        var response = await Client.PostAsJsonAsync("/api/categories", new { name = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetCategory_ReturnsOk_AndUnknownIdReturnsNotFound()
    {
        var created = await CreateCategoryAsync();

        var response = await Client.GetAsync($"/api/categories/{created.Id}");
        var missing = await Client.GetAsync($"/api/categories/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ListCategories_ReturnsCreatedCategoryTypes()
    {
        var museum = await CreateCategoryAsync();
        var cafe = await CreateCategoryAsync();

        var response = await Client.GetAsync("/api/categories");
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryReadModel>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(categories);
        Assert.Contains(categories, x => x.Id == museum.Id && x.Name == museum.Name);
        Assert.Contains(categories, x => x.Id == cafe.Id && x.Name == cafe.Name);
    }

    [Fact]
    public async Task ListPlaces_FilteredByCategory_ReturnsOnlyLinkedPlaces()
    {
        var museum = await CreateCategoryAsync();
        var cafe = await CreateCategoryAsync();
        var museumPlace = await CreatePlaceAsync(museum);
        var cafePlace = await CreatePlaceAsync(cafe);

        var response = await Client.GetAsync($"/api/places?categoryId={museum.Id}");
        var places = await response.Content.ReadFromJsonAsync<List<PlaceListItemReadModel>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(places);
        Assert.Contains(places, x => x.Id == museumPlace.Id);
        Assert.DoesNotContain(places, x => x.Id == cafePlace.Id);
    }

    [Fact]
    public async Task ListPlaces_WithEmptyCategoryId_ReturnsBadRequest()
    {
        var response = await Client.GetAsync($"/api/places?categoryId={Guid.Empty}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetPlaceById_WithEmptyGuid_ReturnsBadRequest()
    {
        var response = await Client.GetAsync($"/api/places/{Guid.Empty}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ListPlaces_ReturnsAssignedCategories()
    {
        var category = await CreateCategoryAsync();
        var place = await CreatePlaceAsync(category);

        var response = await Client.GetAsync("/api/places");
        var places = await response.Content.ReadFromJsonAsync<List<PlaceListItemReadModel>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(places);
        var listed = Assert.Single(places, x => x.Id == place.Id);
        Assert.Contains(listed.Categories, x => x.Id == category.Id && x.Name == category.Name);
    }

    [Fact]
    public async Task CreatePlace_PersistsAttributesAndLinks_AndSendsNotification()
    {
        var category = await CreateCategoryAsync();

        var place = await CreatePlaceAsync(category, district: "Приморський");

        Assert.Equal("Приморський", place.Attributes.District);
        Assert.Equal("вул. Тестова, 1", place.Attributes.Address);
        Assert.Contains(place.Categories, x => x.Id == category.Id);

        var persisted = await DbContext.Places
            .Include(x => x.PlaceCategories)
            .SingleAsync(x => x.Id == new PlaceId(place.Id));

        Assert.Equal("Приморський", persisted.Attributes.District);
        Assert.Contains(persisted.PlaceCategories, x => x.CategoryId == new CategoryId(category.Id));
        Assert.Contains(
            EmailSendingService.Notifications,
            x => x.PlaceId == place.Id && x.Title == place.Title);
    }

    [Fact]
    public async Task CreatePlace_WithUnknownCategory_ReturnsNotFound()
    {
        var response = await Client.PostAsJsonAsync("/api/places", new
        {
            title = UniqueName("Невідома категорія"),
            description = "Опис для перевірки відсутньої категорії",
            categoryIds = new[] { Guid.NewGuid() },
            attributes = new { district = "Центр" }
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreatePlace_WithDuplicateTitle_ReturnsConflict()
    {
        var category = await CreateCategoryAsync();
        var place = await CreatePlaceAsync(category);

        var response = await Client.PostAsJsonAsync("/api/places", new
        {
            title = place.Title,
            description = "Інший опис для дубльованої назви",
            categoryIds = new[] { category.Id },
            attributes = new { district = "Центр" }
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreatePlace_WithInvalidInput_ReturnsBadRequest()
    {
        var response = await Client.PostAsJsonAsync("/api/places", new
        {
            title = "A",
            description = "Короткий валідний опис локації",
            categoryIds = new[] { Guid.NewGuid() },
            attributes = new { district = "Центр" }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdatePlace_ResyncsCategoryLinks()
    {
        var firstCategory = await CreateCategoryAsync();
        var secondCategory = await CreateCategoryAsync();
        var place = await CreatePlaceAsync(firstCategory);

        var response = await Client.PutAsJsonAsync($"/api/places/{place.Id}", new
        {
            title = place.Title,
            description = "Оновлений опис закладу після перевірки",
            categoryIds = new[] { secondCategory.Id },
            attributes = new
            {
                district = "Історичний центр",
                openingHours = "08:00 - 21:00",
                websiteUrl = "https://updated.example.org",
                address = "вул. Оновлена, 7"
            }
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var links = await DbContext.PlaceCategories
            .Where(x => x.PlaceId == new PlaceId(place.Id))
            .Select(x => x.CategoryId.Value)
            .ToListAsync();

        Assert.Equal([secondCategory.Id], links);

        var read = await Client.GetFromJsonAsync<PlaceDetailReadModel>($"/api/places/{place.Id}");
        Assert.NotNull(read);
        Assert.Equal("Історичний центр", read.Attributes.District);
        Assert.Contains(read.Categories, x => x.Id == secondCategory.Id);
    }

    [Fact]
    public async Task UpdatePlace_WithUnknownCategory_ReturnsNotFound()
    {
        var category = await CreateCategoryAsync();
        var place = await CreatePlaceAsync(category);

        var response = await Client.PutAsJsonAsync($"/api/places/{place.Id}", new
        {
            title = place.Title,
            description = "Оновлений опис закладу після перевірки",
            categoryIds = new[] { Guid.NewGuid() },
            attributes = new { district = "Центр" }
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdatePlace_WhenPlaceDoesNotExist_ReturnsNotFound()
    {
        var response = await Client.PutAsJsonAsync($"/api/places/{Guid.NewGuid()}", new
        {
            title = UniqueName("Неіснуючий заклад"),
            description = "Опис для неіснуючого закладу",
            categoryIds = new[] { Guid.NewGuid() },
            attributes = new { district = "Центр" }
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeletePlace_RemovesPlaceLinksAndImages()
    {
        var category = await CreateCategoryAsync();
        var place = await CreatePlaceAsync(category);
        await UploadImageAsync(place.Id);

        var response = await Client.DeleteAsync($"/api/places/{place.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(await DbContext.Places.AnyAsync(x => x.Id == new PlaceId(place.Id)));
        Assert.False(await DbContext.PlaceCategories.AnyAsync(x => x.PlaceId == new PlaceId(place.Id)));
        Assert.False(await DbContext.PlaceImages.AnyAsync(x => x.PlaceId == new PlaceId(place.Id)));
    }

    [Fact]
    public async Task DeletePlace_WhenPlaceDoesNotExist_ReturnsNotFound()
    {
        var response = await Client.DeleteAsync($"/api/places/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UploadImage_ToExistingPlace_CreatesAttachmentRow()
    {
        var category = await CreateCategoryAsync();
        var place = await CreatePlaceAsync(category);

        var uploaded = await UploadImageAsync(place.Id);

        Assert.Equal("photo.png", uploaded.OriginalName);
        Assert.True(await DbContext.PlaceImages.AnyAsync(x => x.Id == new PlaceImageId(uploaded.Id)));
    }

    [Fact]
    public async Task UploadImage_ToUnknownPlace_ReturnsNotFound()
    {
        using var form = CreateImageForm();

        var response = await Client.PostAsync($"/api/places/{Guid.NewGuid()}/images", form);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<CategoryReadModel> CreateCategoryAsync()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/categories",
            new { name = UniqueName("Категорія") });

        response.EnsureSuccessStatusCode();
        var category = await response.Content.ReadFromJsonAsync<CategoryReadModel>();
        Assert.NotNull(category);
        return category;
    }

    private async Task<PlaceDetailReadModel> CreatePlaceAsync(
        CategoryReadModel category,
        string district = "Центр")
    {
        var response = await Client.PostAsJsonAsync("/api/places", new
        {
            title = UniqueName("Заклад"),
            description = "Опис закладу для інтеграційної перевірки",
            categoryIds = new[] { category.Id },
            attributes = new
            {
                district,
                openingHours = "09:00 - 20:00",
                websiteUrl = "https://example.org",
                address = "вул. Тестова, 1"
            }
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var place = await response.Content.ReadFromJsonAsync<PlaceDetailReadModel>();
        Assert.NotNull(place);
        return place;
    }

    private async Task<PlaceImageSummaryReadModel> UploadImageAsync(Guid placeId)
    {
        using var form = CreateImageForm();

        var response = await Client.PostAsync($"/api/places/{placeId}/images", form);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var uploaded = await response.Content.ReadFromJsonAsync<PlaceImageSummaryReadModel>();
        Assert.NotNull(uploaded);
        return uploaded;
    }

    private static MultipartFormDataContent CreateImageForm()
    {
        var fileContent = new ByteArrayContent([0x89, 0x50, 0x4E, 0x47]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");

        var form = new MultipartFormDataContent
        {
            { fileContent, "file", "photo.png" }
        };

        return form;
    }

    private static string UniqueName(string prefix) => $"{prefix} {Guid.NewGuid():N}"[..(prefix.Length + 10)];
}
