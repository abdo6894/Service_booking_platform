using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Queries.GetPaymentByBookingId
{
    public record GetPaymentByBookingIdQuery(int BookingId) : IRequest<PaymentDto?>;

}
