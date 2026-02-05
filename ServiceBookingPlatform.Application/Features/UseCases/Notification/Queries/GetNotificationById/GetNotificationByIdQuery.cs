using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Notification.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.Queries.GetNotificationById
{
    public record GetNotificationByIdQuery(int Id) : IRequest<NotificationDto>;
}
