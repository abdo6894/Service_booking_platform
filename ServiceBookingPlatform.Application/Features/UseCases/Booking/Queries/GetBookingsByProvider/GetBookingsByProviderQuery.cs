using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetBookingsByProvider
{
    public record GetBookingsByProviderQuery(int ProviderId) : IRequest<List<BookingDto>>;
}
