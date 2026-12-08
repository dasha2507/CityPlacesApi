using Api.Contracts;
using FluentValidation;

namespace Api.Validation;

public sealed class CreatePlaceRequestValidator : AbstractValidator<CreatePlaceRequest>
{
    public CreatePlaceRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty().WithMessage("Title is required.")
            .Length(3, 255).WithMessage("Title must be between 3 and 255 characters.");

        RuleFor(request => request.Description)
            .NotEmpty().WithMessage("Description is required.")
            .Length(3, 500).WithMessage("Description must be between 3 and 500 characters.");

        RuleFor(request => request.CategoryIds)
            .NotNull().WithMessage("CategoryIds is required.")
            .Must(ids => ids.Count > 0).WithMessage("At least one category id is required.");

        RuleForEach(request => request.CategoryIds)
            .NotEqual(Guid.Empty).WithMessage("Category id must not be empty.");
    }
}

public sealed class UpdatePlaceRequestValidator : AbstractValidator<UpdatePlaceRequest>
{
    public UpdatePlaceRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty().WithMessage("Title is required.")
            .Length(3, 255).WithMessage("Title must be between 3 and 255 characters.");

        RuleFor(request => request.Description)
            .NotEmpty().WithMessage("Description is required.")
            .Length(3, 500).WithMessage("Description must be between 3 and 500 characters.");

        RuleFor(request => request.CategoryIds)
            .NotNull().WithMessage("CategoryIds is required.")
            .Must(ids => ids.Count > 0).WithMessage("At least one category id is required.");

        RuleForEach(request => request.CategoryIds)
            .NotEqual(Guid.Empty).WithMessage("Category id must not be empty.");
    }
}

public sealed class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(255).WithMessage("Category name must be at most 255 characters.");
    }
}
