using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Commands.RemoveReivew
{
    public class DeleteReviewCommandValidator : AbstractValidator<DeleteReviewCommand>
    {
        public DeleteReviewCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid review ID");
        }
    }
}
