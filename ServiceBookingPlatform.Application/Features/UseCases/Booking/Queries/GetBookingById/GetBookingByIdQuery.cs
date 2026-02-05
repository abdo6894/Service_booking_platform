using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetBookingById
{
    public record GetBookingByIdQuery(int Id) : IRequest<BookingDto>;
}
