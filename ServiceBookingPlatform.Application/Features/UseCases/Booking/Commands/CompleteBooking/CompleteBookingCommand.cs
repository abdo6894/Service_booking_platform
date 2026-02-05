using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Commands.CompleteBooking
{
    // Complete Booking Command
    public record CompleteBookingCommand(int Id) : IRequest<BookingDto>;
}
