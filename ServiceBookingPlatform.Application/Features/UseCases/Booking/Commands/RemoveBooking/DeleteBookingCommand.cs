using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Commands.RemoveBooking
{
    // Delete Booking Command
    public record DeleteBookingCommand(int Id) : IRequest<bool>;
}
