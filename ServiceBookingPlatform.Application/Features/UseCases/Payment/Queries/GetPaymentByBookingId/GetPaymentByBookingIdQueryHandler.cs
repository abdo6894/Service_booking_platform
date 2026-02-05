using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Queries.GetPaymentByBookingId
{
    public class GetPaymentByBookingIdQueryHandler : IRequestHandler<GetPaymentByBookingIdQuery, PaymentDto?>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMapper _mapper;

        public GetPaymentByBookingIdQueryHandler(IPaymentRepository paymentRepository, IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        public async Task<PaymentDto?> Handle(GetPaymentByBookingIdQuery request, CancellationToken cancellationToken)
        {
            var payment = await _paymentRepository.GetByBookingIdAsync(request.BookingId);
            return payment != null ? _mapper.Map<PaymentDto>(payment) : null;
        }
    }
}
