using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.Commands.MarkAsRead
{
    public record MarkAsReadCommand(int Id) : IRequest<bool>;
}
