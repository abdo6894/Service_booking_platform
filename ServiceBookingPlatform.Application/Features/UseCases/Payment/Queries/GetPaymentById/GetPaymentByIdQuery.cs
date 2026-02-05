// ========== Queries/GetPaymentByIdQuery.cs ==========
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Queries.GetPaymentById
{
    public record GetPaymentByIdQuery(int Id) : IRequest<PaymentDto>;
}
