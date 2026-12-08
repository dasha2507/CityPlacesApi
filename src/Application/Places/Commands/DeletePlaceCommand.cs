using Application.Abstractions;
using Domain.Errors;
using Domain.StronglyTypedIds;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Places.Commands;

public sealed record DeletePlaceCommand(Guid Id)
    : IRequest<Either<PlaceError, LanguageExt.Unit>>;

public sealed class DeletePlaceCommandValidator : AbstractValidator<DeletePlaceCommand>
{
    public DeletePlaceCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEqual(Guid.Empty).WithMessage("Place id must not be empty.");
    }
}

public sealed class DeletePlaceCommandHandler(IPlaceRepository placeRepository)
    : IRequestHandler<DeletePlaceCommand, Either<PlaceError, LanguageExt.Unit>>
{
    public async Task<Either<PlaceError, LanguageExt.Unit>> Handle(
        DeletePlaceCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var placeId = new PlaceId(request.Id);
            var placeOption = await placeRepository.GetByIdAsync(placeId, cancellationToken);

            if (placeOption.IsNone)
            {
                return Prelude.Left<PlaceError, LanguageExt.Unit>(new PlaceError.NotFound(placeId));
            }

            var place = placeOption.IfNone(() => throw new InvalidOperationException("Place must exist."));

            await placeRepository.DeleteAsync(place, cancellationToken);
            await placeRepository.SaveChangesAsync(cancellationToken);

            return Prelude.Right<PlaceError, LanguageExt.Unit>(LanguageExt.Unit.Default);
        }
        catch (Exception ex)
        {
            return Prelude.Left<PlaceError, LanguageExt.Unit>(
                new PlaceError.Unhandled($"Failed to delete place: {ex.Message}", ex));
        }
    }
}