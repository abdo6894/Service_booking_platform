using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.Commands.MarkAsRead
{
    public class MarkAsReadCommandValidator : AbstractValidator<MarkAsReadCommand>
    {
        public MarkAsReadCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid notification ID");
        }
    }
}
