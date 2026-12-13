using Application.Abstractions;
using Domain.StronglyTypedIds;
using LanguageExt;
using MediatR;

namespace Application.Places.Queries;

public sealed record GetAllPlacesQuery(Guid? CategoryId = null)
    : IRequest<IReadOnlyList<PlaceListItemReadModel>>;

public sealed class GetAllPlacesQueryHandler(IPlaceQueries placeQueries)
    : IRequestHandler<GetAllPlacesQuery, IReadOnlyList<PlaceListItemReadModel>>
{
    public Task<IReadOnlyList<PlaceListItemReadModel>> Handle(
        GetAllPlacesQuery request,
        CancellationToken cancellationToken) =>
        placeQueries.GetAllAsync(request.CategoryId, cancellationToken);
}

public sealed record GetPlaceByIdQuery(Guid Id)
    : IRequest<Option<PlaceDetailReadModel>>;

public sealed class GetPlaceByIdQueryHandler(IPlaceQueries placeQueries)
    : IRequestHandler<GetPlaceByIdQuery, Option<PlaceDetailReadModel>>
{
    public Task<Option<PlaceDetailReadModel>> Handle(
        GetPlaceByIdQuery request,
        CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
        {
            return Task.FromResult(Option<PlaceDetailReadModel>.None);
        }

        return placeQueries.GetByIdAsync(new PlaceId(request.Id), cancellationToken);
    }
}