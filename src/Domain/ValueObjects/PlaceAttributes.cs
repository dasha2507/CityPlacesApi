namespace Domain.ValueObjects;

public sealed record PlaceAttributes
{
    public string? District { get; init; }
    public string? OpeningHours { get; init; }
    public string? WebsiteUrl { get; init; }
    public string? Address { get; init; }

    public PlaceAttributes()
    {
    }

    public PlaceAttributes(
        string? district,
        string? openingHours,
        string? websiteUrl,
        string? address = null)
    {
        District = NormalizeNullable(district);
        OpeningHours = NormalizeNullable(openingHours);
        WebsiteUrl = NormalizeNullable(websiteUrl);
        Address = NormalizeNullable(address);
    }

    public static PlaceAttributes Empty() => new();

    private static string? NormalizeNullable(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}