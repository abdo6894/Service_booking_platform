using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Commands.ProcessPayment
{
    public record ProcessPaymentCommand(int BookingId, int PaymentMethod) : IRequest<PaymentDto>;

}
