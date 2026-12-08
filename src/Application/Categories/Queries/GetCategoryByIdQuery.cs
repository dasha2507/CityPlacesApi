using Application.Abstractions;
using Domain.StronglyTypedIds;
using LanguageExt;
using MediatR;

namespace Application.Categories.Queries;

public sealed record GetCategoryByIdQuery(Guid Id)
    : IRequest<Option<CategoryReadModel>>;

public sealed class GetCategoryByIdQueryHandler(ICategoryQueries categoryQueries)
    : IRequestHandler<GetCategoryByIdQuery, Option<CategoryReadModel>>
{
    public Task<Option<CategoryReadModel>> Handle(
        GetCategoryByIdQuery request,
        CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
        {
            return Task.FromResult(Option<CategoryReadModel>.None);
        }

        return categoryQueries.GetByIdAsync(new CategoryId(request.Id), cancellationToken);
    }
}