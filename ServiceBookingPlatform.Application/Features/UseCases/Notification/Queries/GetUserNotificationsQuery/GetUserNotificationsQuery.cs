using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Notification.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.Queries.GetUserNotificationsQuery
{
    public record GetUserNotificationsQuery(int UserId) : IRequest<List<NotificationDto>>;

}
