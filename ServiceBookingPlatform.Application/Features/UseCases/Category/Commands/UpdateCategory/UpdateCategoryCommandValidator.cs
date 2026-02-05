using FluentValidation;
using ServiceBookingPlatform.Application.Features.Category.Commands;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Commands.UpdateCategory
{
    public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid category ID");

            RuleFor(x => x.Name)
                .MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.Name));

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.IconUrl)
                .MaximumLength(500)
                .When(x => !string.IsNullOrEmpty(x.IconUrl));
        }
    }
}
