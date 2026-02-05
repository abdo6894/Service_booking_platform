using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Commands.CreateReviwe
{
    public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
    {
        public CreateReviewCommandValidator()
        {
            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5");

            RuleFor(x => x.Comment)
                .NotEmpty().WithMessage("Comment is required")
                .MaximumLength(2000);

            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("Valid customer is required");

            RuleFor(x => x.ServiceId)
                .GreaterThan(0).WithMessage("Valid service is required");
        }
    }
}
