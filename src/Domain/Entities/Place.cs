using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class Place
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public string Address { get; private set; }

    public PlaceCategory Category { get; private set; }

    public double Latitude { get; private set; }

    public double Longitude { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public Place(
        Guid id,
        string name,
        string description,
        string address,
        PlaceCategory category,
        double latitude,
        double longitude,
        DateTime createdAtUtc)
    {
        if (id == Guid.Empty)
            throw new DomainValidationException("Ідентифікатор локації не може бути порожнім.");

        Id = id;
        Name = ValidateAndNormalizeName(name);
        Description = description?.Trim() ?? string.Empty;
        Address = ValidateAndNormalizeAddress(address);
        Category = category;
        ValidateCoordinates(latitude, longitude);
        Latitude = latitude;
        Longitude = longitude;
        CreatedAtUtc = createdAtUtc;
    }

    public void UpdateDetails(
        string name,
        string description,
        string address,
        PlaceCategory category,
        double latitude,
        double longitude)
    {
        Name = ValidateAndNormalizeName(name);
        Description = description?.Trim() ?? string.Empty;
        Address = ValidateAndNormalizeAddress(address);
        Category = category;
        ValidateCoordinates(latitude, longitude);
        Latitude = latitude;
        Longitude = longitude;
    }

    private static string ValidateAndNormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainValidationException("Назва локації обов'язкова.");

        string trimmed = name.Trim();
        if (trimmed.Length > 150)
            throw new DomainValidationException("Назва локації не може перевищувати 150 символів.");

        return trimmed;
    }

    private static string ValidateAndNormalizeAddress(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new DomainValidationException("Адреса локації обов'язкова.");

        string trimmed = address.Trim();
        if (trimmed.Length > 250)
            throw new DomainValidationException("Адреса локації не може перевищувати 250 символів.");

        return trimmed;
    }

    private static void ValidateCoordinates(double latitude, double longitude)
    {
        if (latitude is < -90 or > 90)
            throw new DomainValidationException("Широта має бути в межах від -90 до 90.");

        if (longitude is < -180 or > 180)
            throw new DomainValidationException("Довгота має бути в межах від -180 до 180.");
    }
}