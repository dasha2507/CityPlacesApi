using Domain.StronglyTypedIds;

namespace Domain.Errors;

public abstract record CategoryError(string Message)
{
    public sealed record AlreadyExists(string Name)
        : CategoryError($"Category with name '{Name}' already exists.");

    public sealed record NotFound(CategoryId Id)
        : CategoryError($"Category with id '{Id.Value}' was not found.");

    public sealed record Unhandled(string Message, Exception? Exception = null)
        : CategoryError(Message);
}

public abstract record PlaceError(string Message)
{
    public sealed record AlreadyExists(string Title)
        : PlaceError($"Place with title '{Title}' already exists.");

    public sealed record NotFound(PlaceId Id)
        : PlaceError($"Place with id '{Id.Value}' was not found.");

    public sealed record CategoriesNotFound(IReadOnlyCollection<CategoryId> MissingCategoryIds)
        : PlaceError($"Categories not found: {string.Join(", ", MissingCategoryIds.Select(x => x.Value))}");

    public sealed record Unhandled(string Message, Exception? Exception = null)
        : PlaceError(Message);
}