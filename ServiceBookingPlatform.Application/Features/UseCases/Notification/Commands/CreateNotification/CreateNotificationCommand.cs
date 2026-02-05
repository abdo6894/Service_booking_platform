using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Notification.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.Commands.CreateNotification
{
    public record CreateNotificationCommand : IRequest<NotificationDto>
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public int Type { get; set; }
        public int UserId { get; set; }
    }
}
