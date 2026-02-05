using FluentValidation;
using ServiceBookingPlatform.Application.Features.Category.Commands;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Commands.CreateCategory
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required")
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(500);

            RuleFor(x => x.IconUrl)
                .NotEmpty().WithMessage("Icon URL is required")
                .MaximumLength(500);
        }
    }
}
