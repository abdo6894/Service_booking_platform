using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.Commands.DeleteNotification
{

    public class DeleteNotificationCommandValidator : AbstractValidator<DeleteNotificationCommand>
    {
        public DeleteNotificationCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid notification ID");
        }
    }

}
