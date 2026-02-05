using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;
using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Commands.UpdatePaymentStatues
{
    public record UpdatePaymentStatusCommand(int Id, PaymentStatus Status) : IRequest<PaymentDto>;

}
