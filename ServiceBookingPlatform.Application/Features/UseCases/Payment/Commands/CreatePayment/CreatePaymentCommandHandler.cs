using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;
using ServiceBookingPlatform.Domain.Enums;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Commands.CreatePayment
{
    public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, PaymentDto>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMapper _mapper;

        public CreatePaymentCommandHandler(IPaymentRepository paymentRepository, IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        public async Task<PaymentDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {
            var payment = new Domain.Entities.Payment
            {
                Amount = request.Amount,
                PaymentMethod = (PaymentMethod)request.PaymentMethod,
                BookingId = request.BookingId,
                Currency = "EGP",
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _paymentRepository.AddAsync(payment);
            return _mapper.Map<PaymentDto>(payment);
        }
    }
}
