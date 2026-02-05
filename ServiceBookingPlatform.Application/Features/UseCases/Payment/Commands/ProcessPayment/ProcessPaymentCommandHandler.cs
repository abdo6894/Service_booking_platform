using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;
using ServiceBookingPlatform.Domain.Enums;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Commands.ProcessPayment
{
    public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand, PaymentDto>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public ProcessPaymentCommandHandler(IPaymentRepository paymentRepository, IBookingRepository bookingRepository, IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<PaymentDto> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
        {
            var booking = await _bookingRepository.GetByIdAsync(request.BookingId);

            var payment = new Domain.Entities.Payment
            {
                Amount = booking.TotalPrice ?? 0,
                PaymentMethod = (PaymentMethod)request.PaymentMethod,
                BookingId = request.BookingId,
                Currency = "EGP",
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _paymentRepository.AddAsync(payment);

            // Simulate payment processing
            payment.Status = PaymentStatus.Completed;
            payment.TransactionId = $"TXN-{DateTime.UtcNow.Ticks}";
            await _paymentRepository.UpdateAsync(payment);

            return _mapper.Map<PaymentDto>(payment);
        }
    }
}