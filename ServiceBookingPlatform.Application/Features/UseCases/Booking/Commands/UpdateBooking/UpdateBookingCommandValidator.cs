using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Commands.UpdateBooking
{

    public class UpdateBookingCommandValidator : AbstractValidator<UpdateBookingCommand>
    {
        public UpdateBookingCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid booking ID");

            RuleFor(x => x.StartTime)
                .GreaterThan(DateTime.UtcNow)
                .When(x => x.StartTime.HasValue);

            RuleFor(x => x.EndTime)
                .GreaterThan(x => x.StartTime ?? DateTime.UtcNow)
                .When(x => x.EndTime.HasValue);

            RuleFor(x => x.Notes)
                .MaximumLength(1000)
                .When(x => !string.IsNullOrEmpty(x.Notes));
        }
    }
}
