using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;
using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetBookingsByStatus
{
    public record GetBookingsByStatusQuery(BookingStatus Status) : IRequest<List<BookingDto>>;

}
