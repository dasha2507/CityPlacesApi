namespace Domain.StronglyTypedIds;

public readonly record struct PlaceId(Guid Value)
{
    public static PlaceId New() => new(Guid.NewGuid());
    public static PlaceId Empty() => new(Guid.Empty);
    public bool IsEmpty => Value == Guid.Empty;
    public override string ToString() => Value.ToString();
}

public readonly record struct CategoryId(Guid Value)
{
    public static CategoryId New() => new(Guid.NewGuid());
    public static CategoryId Empty() => new(Guid.Empty);
    public bool IsEmpty => Value == Guid.Empty;
    public override string ToString() => Value.ToString();
}

public readonly record struct PlaceImageId(Guid Value)
{
    public static PlaceImageId New() => new(Guid.NewGuid());
    public static PlaceImageId Empty() => new(Guid.Empty);
    public bool IsEmpty => Value == Guid.Empty;
    public override string ToString() => Value.ToString();
}