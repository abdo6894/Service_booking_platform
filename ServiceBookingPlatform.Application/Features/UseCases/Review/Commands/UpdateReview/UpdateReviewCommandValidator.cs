using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Commands.UpdateReview
{
    public class UpdateReviewCommandValidator : AbstractValidator<UpdateReviewCommand>
    {
        public UpdateReviewCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid review ID");

            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5)
                .When(x => x.Rating.HasValue);

            RuleFor(x => x.Comment)
                .MaximumLength(2000)
                .When(x => !string.IsNullOrEmpty(x.Comment));
        }
    }
}
