using Domain.StronglyTypedIds;

namespace Domain.Entities;

public sealed class Category
{
    private Category()
    {
    }

    private Category(
        CategoryId id,
        string name,
        DateTime createdAtUtc,
        DateTime? updatedAtUtc)
    {
        Id = id;
        Name = name;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    public CategoryId Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public static Category New(string name, DateTime? utcNow = null)
    {
        var normalizedName = ValidateAndNormalizeName(name);
        var now = EnsureUtc(utcNow ?? DateTime.UtcNow);
        return new Category(CategoryId.New(), normalizedName, now, null);
    }

    public void Rename(string name, DateTime? utcNow = null)
    {
        var normalizedName = ValidateAndNormalizeName(name);
        Name = normalizedName;
        UpdatedAtUtc = EnsureUtc(utcNow ?? DateTime.UtcNow);
    }

    private static string ValidateAndNormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.", nameof(name));

        var trimmed = name.Trim();
        if (trimmed.Length > 255)
            throw new ArgumentException("Category name cannot exceed 255 characters.", nameof(name));

        return trimmed;
    }

    private static DateTime EnsureUtc(DateTime dateTime) =>
        dateTime.Kind == DateTimeKind.Utc
            ? dateTime
            : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
}