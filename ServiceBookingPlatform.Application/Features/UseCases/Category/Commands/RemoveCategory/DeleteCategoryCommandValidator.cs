using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Commands.RemoveCategory
{
    public class DeleteCategoryCommandValidator : AbstractValidator<DeleteCategoryCommand>
    {
        public DeleteCategoryCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid category ID");
        }
    }
}
