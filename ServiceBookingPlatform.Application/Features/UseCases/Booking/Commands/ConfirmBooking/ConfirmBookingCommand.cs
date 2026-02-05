using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Commands.ConfirmBooking
{
    // Confirm Booking Command
    public record ConfirmBookingCommand(int Id) : IRequest<BookingDto>;
}
