using MediatR;
using ServiceBookingPlatform.Application.Common.Pagination;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetAllBookings
{
    public record GetAllBookingsQuery(int PageNumber = 1, int PageSize = 10) : IRequest<PagedResult<BookingDto>>;
}
