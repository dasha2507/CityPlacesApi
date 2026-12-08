using Application.Abstractions;
using Domain.Errors;
using Domain.StronglyTypedIds;
using Domain.ValueObjects;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Places.Commands;

public sealed record UpdatePlaceCommand(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyList<Guid> CategoryIds,
    PlaceAttributesInput? Attributes)
    : IRequest<Either<PlaceError, PlaceDetailReadModel>>;

public sealed class UpdatePlaceCommandValidator : AbstractValidator<UpdatePlaceCommand>
{
    public UpdatePlaceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEqual(Guid.Empty).WithMessage("Place id must not be empty.");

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

public sealed class UpdatePlaceCommandHandler(IPlaceRepository placeRepository)
    : IRequestHandler<UpdatePlaceCommand, Either<PlaceError, PlaceDetailReadModel>>
{
    public Task<Either<PlaceError, PlaceDetailReadModel>> Handle(
        UpdatePlaceCommand request,
        CancellationToken cancellationToken)
    {
        return placeRepository.ExecuteInTransactionAsync(async ct =>
        {
            try
            {
                var placeId = new PlaceId(request.Id);
                var placeOption = await placeRepository.GetByIdAsync(placeId, ct);

                if (placeOption.IsNone)
                {
                    return Prelude.Left<PlaceError, PlaceDetailReadModel>(new PlaceError.NotFound(placeId));
                }

                var place = placeOption.IfNone(() => throw new InvalidOperationException("Place must exist."));

                var normalizedTitle = request.Title.Trim();
                var titleTaken = await placeRepository.ExistsByTitleAsync(
                    normalizedTitle,
                    place.Id,
                    ct);

                if (titleTaken)
                {
                    return Prelude.Left<PlaceError, PlaceDetailReadModel>(
                        new PlaceError.AlreadyExists(normalizedTitle));
                }

                var requestedIds = request.CategoryIds
                    .Select(id => new CategoryId(id))
                    .Distinct()
                    .ToList();

                var existingIds = (await placeRepository.GetExistingCategoryIdsAsync(requestedIds, ct))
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

                place.UpdateDetails(normalizedTitle, request.Description.Trim(), attrs);
                place.SyncCategories(requestedIds);

                await placeRepository.SaveChangesAsync(ct);

                var dto = new PlaceDetailReadModel(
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
                    place.Images
                        .Select(img => new PlaceImageSummaryReadModel(
                            img.Id.Value,
                            img.OriginalName,
                            $"{place.Id.Value}/{img.Id.Value}{Path.GetExtension(img.OriginalName)}",
                            img.CreatedAtUtc))
                        .ToList());

                return Prelude.Right<PlaceError, PlaceDetailReadModel>(dto);
            }
            catch (Exception ex)
            {
                return Prelude.Left<PlaceError, PlaceDetailReadModel>(
                    new PlaceError.Unhandled($"Failed to update place: {ex.Message}", ex));
            }
        }, cancellationToken);
    }
}