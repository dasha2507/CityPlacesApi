using Application.Abstractions;
using Domain.Entities;
using Domain.Errors;
using FluentValidation;
using LanguageExt;
using MediatR;

namespace Application.Categories.Commands;

public sealed record CreateCategoryCommand(string Name)
    : IRequest<Either<CategoryError, CategoryReadModel>>;

public sealed class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(255).WithMessage("Category name must be at most 255 characters.");
    }
}

public sealed class CreateCategoryCommandHandler(
    ICategoryRepository categoryRepository)
    : IRequestHandler<CreateCategoryCommand, Either<CategoryError, CategoryReadModel>>
{
    public async Task<Either<CategoryError, CategoryReadModel>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var normalizedName = request.Name.Trim();
            var exists = await categoryRepository.ExistsByNameAsync(normalizedName, cancellationToken);
            if (exists)
            {
                return Prelude.Left<CategoryError, CategoryReadModel>(
                    new CategoryError.AlreadyExists(normalizedName));
            }

            var category = Category.New(normalizedName);
            await categoryRepository.AddAsync(category, cancellationToken);
            await categoryRepository.SaveChangesAsync(cancellationToken);

            var model = new CategoryReadModel(
                category.Id.Value,
                category.Name,
                category.CreatedAtUtc,
                category.UpdatedAtUtc);

            return Prelude.Right<CategoryError, CategoryReadModel>(model);
        }
        catch (Exception ex)
        {
            return Prelude.Left<CategoryError, CategoryReadModel>(
                new CategoryError.Unhandled($"Failed to create category: {ex.Message}", ex));
        }
    }
}