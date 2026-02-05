using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Commands.CancelBooking
{
    // Cancel Booking Command
    public record CancelBookingCommand(int Id, string Reason) : IRequest<BookingDto>;
}
