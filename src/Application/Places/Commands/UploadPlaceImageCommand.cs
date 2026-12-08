using Application.Abstractions;
using Domain.Errors;
using Domain.StronglyTypedIds;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Places.Commands;

public sealed record UploadPlaceImageCommand(
    Guid PlaceId,
    string FileName,
    Stream Content)
    : IRequest<Either<PlaceError, PlaceImageSummaryReadModel>>;

public sealed class UploadPlaceImageCommandValidator : AbstractValidator<UploadPlaceImageCommand>
{
    public UploadPlaceImageCommandValidator()
    {
        RuleFor(x => x.PlaceId)
            .NotEqual(Guid.Empty).WithMessage("Place id must not be empty.");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("File name is required.")
            .MaximumLength(255).WithMessage("File name must be at most 255 characters.");

        RuleFor(x => x.Content)
            .NotNull().WithMessage("File content is required.")
            .Must(s => s.Length > 0).WithMessage("File content must not be empty.");
    }
}

public sealed class UploadPlaceImageCommandHandler(
    IPlaceRepository placeRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadPlaceImageCommand, Either<PlaceError, PlaceImageSummaryReadModel>>
{
    public async Task<Either<PlaceError, PlaceImageSummaryReadModel>> Handle(
        UploadPlaceImageCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var placeId = new PlaceId(request.PlaceId);
            var placeOption = await placeRepository.GetByIdAsync(placeId, cancellationToken);

            if (placeOption.IsNone)
            {
                return Prelude.Left<PlaceError, PlaceImageSummaryReadModel>(new PlaceError.NotFound(placeId));
            }

            var place = placeOption.IfNone(() => throw new InvalidOperationException("Place must exist."));

            var image = place.AddImage(request.FileName);
            var extension = Path.GetExtension(request.FileName);
            var storagePath = await fileStorage.SavePlaceImageAsync(
                place.Id,
                image.Id,
                extension,
                request.Content,
                cancellationToken);

            await placeRepository.SaveChangesAsync(cancellationToken);

            return Prelude.Right<PlaceError, PlaceImageSummaryReadModel>(
                new PlaceImageSummaryReadModel(
                    image.Id.Value,
                    image.OriginalName,
                    storagePath,
                    image.CreatedAtUtc));
        }
        catch (Exception ex)
        {
            return Prelude.Left<PlaceError, PlaceImageSummaryReadModel>(
                new PlaceError.Unhandled($"Failed to upload image: {ex.Message}", ex));
        }
    }
}