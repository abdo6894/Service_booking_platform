using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Commands.CreatePayment
{
    public record CreatePaymentCommand : IRequest<PaymentDto>
    {
        public decimal Amount { get; set; }
        public int PaymentMethod { get; set; }
        public int BookingId { get; set; }
    }
}
