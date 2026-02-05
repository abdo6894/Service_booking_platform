using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.Commands.DeleteNotification
{
    public record DeleteNotificationCommand(int Id) : IRequest<bool>;

}
