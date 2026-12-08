using Application.Abstractions;
using Domain.Entities;
using Domain.Errors;
using Domain.StronglyTypedIds;
using Domain.ValueObjects;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Places.Commands;

public sealed record PlaceAttributesInput(
    string? District,
    string? OpeningHours,
    string? WebsiteUrl,
    string? Address);

public sealed record CreatePlaceCommand(
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    PlaceAttributesInput? Attributes)
    : IRequest<Either<PlaceError, PlaceDetailReadModel>>;

public sealed class CreatePlaceCommandValidator : AbstractValidator<CreatePlaceCommand>
{
    public CreatePlaceCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .Length(3, 255).WithMessage("Title must be between 3 and 255 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .Length(3, 500).WithMessage("Description must be between 3 and 500 characters.");

        RuleFor(x => x.CategoryIds)
            .NotNull().WithMessage("CategoryIds is required.")
            .Must(ids => ids.Count > 0).WithMessage("At least one category id is required.");

        RuleForEach(x => x.CategoryIds)
            .NotEqual(Guid.Empty).WithMessage("Category id must not be empty.");
    }
}

public sealed class CreatePlaceCommandHandler(
    IPlaceRepository placeRepository,
    IEmailSendingService emailSendingService)
    : IRequestHandler<CreatePlaceCommand, Either<PlaceError, PlaceDetailReadModel>>
{
    public async Task<Either<PlaceError, PlaceDetailReadModel>> Handle(
        CreatePlaceCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var normalizedTitle = request.Title.Trim();
            var exists = await placeRepository.ExistsByTitleAsync(normalizedTitle, null, cancellationToken);
            if (exists)
            {
                return Prelude.Left<PlaceError, PlaceDetailReadModel>(
                    new PlaceError.AlreadyExists(normalizedTitle));
            }

            var requestedIds = request.CategoryIds
                .Select(id => new CategoryId(id))
                .Distinct()
                .ToList();

            var existingIds = (await placeRepository.GetExistingCategoryIdsAsync(requestedIds, cancellationToken))
                .ToHashSet();

            var missingIds = requestedIds.Where(id => !existingIds.Contains(id)).ToList();
            if (missingIds.Count > 0)
            {
                return Prelude.Left<PlaceError, PlaceDetailReadModel>(
                    new PlaceError.CategoriesNotFound(missingIds));
            }

            var attrs = request.Attributes is null
                ? PlaceAttributes.Empty()
                : new PlaceAttributes(
                    request.Attributes.District,
                    request.Attributes.OpeningHours,
                    request.Attributes.WebsiteUrl,
                    request.Attributes.Address);

            var place = Place.New(
                normalizedTitle,
                request.Description.Trim(),
                attrs,
                requestedIds);

            await placeRepository.AddAsync(place, cancellationToken);
            await placeRepository.SaveChangesAsync(cancellationToken);

            await emailSendingService.SendPlaceCreatedNotificationAsync(
                place.Id,
                place.Title,
                cancellationToken);

            var readModel = new PlaceDetailReadModel(
                place.Id.Value,
                place.Title,
                place.Description,
                place.CreatedAtUtc,
                place.UpdatedAtUtc,
                new PlaceAttributesReadModel(
                    place.Attributes.District,
                    place.Attributes.OpeningHours,
                    place.Attributes.WebsiteUrl,
                    place.Attributes.Address),
                place.PlaceCategories
                    .Select(pc => new PlaceCategorySummaryReadModel(pc.CategoryId.Value, string.Empty))
                    .ToList(),
                []);

            return Prelude.Right<PlaceError, PlaceDetailReadModel>(readModel);
        }
        catch (Exception ex)
        {
            return Prelude.Left<PlaceError, PlaceDetailReadModel>(
                new PlaceError.Unhandled($"Failed to create place: {ex.Message}", ex));
        }
    }
}