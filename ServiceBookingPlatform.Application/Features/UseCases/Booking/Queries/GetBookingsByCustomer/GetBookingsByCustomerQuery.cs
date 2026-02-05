using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetBookingsByCustomer
{
    public record GetBookingsByCustomerQuery(int CustomerId) : IRequest<List<BookingDto>>;
}
