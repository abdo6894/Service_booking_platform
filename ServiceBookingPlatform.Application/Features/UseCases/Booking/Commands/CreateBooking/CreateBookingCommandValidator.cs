using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Commands.CreateBooking
{
    public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
    {
        public CreateBookingCommandValidator()
        {
            RuleFor(x => x.ServiceId)
                .GreaterThan(0).WithMessage("Valid service is required");

            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("Valid customer is required");

            RuleFor(x => x.BookingDate)
                .NotEmpty().WithMessage("Booking date is required")
                .GreaterThanOrEqualTo(DateTime.UtcNow.Date);

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Start time is required")
                .GreaterThan(DateTime.UtcNow);

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("End time is required")
                .GreaterThan(x => x.StartTime);

            RuleFor(x => x.Location)
                .MaximumLength(500)
                .When(x => !string.IsNullOrEmpty(x.Location));

            RuleFor(x => x.Notes)
                .MaximumLength(1000)
                .When(x => !string.IsNullOrEmpty(x.Notes));
        }
    }
}
