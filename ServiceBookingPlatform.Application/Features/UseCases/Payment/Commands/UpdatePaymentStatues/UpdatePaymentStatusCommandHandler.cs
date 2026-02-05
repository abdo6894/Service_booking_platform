using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Commands.UpdatePaymentStatues
{
    public class UpdatePaymentStatusCommandHandler : IRequestHandler<UpdatePaymentStatusCommand, PaymentDto>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMapper _mapper;

        public UpdatePaymentStatusCommandHandler(IPaymentRepository paymentRepository, IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        public async Task<PaymentDto> Handle(UpdatePaymentStatusCommand request, CancellationToken cancellationToken)
        {
            await _paymentRepository.UpdateStatusAsync(request.Id, request.Status);
            var payment = await _paymentRepository.GetByIdAsync(request.Id);
            return _mapper.Map<PaymentDto>(payment);
        }
    }
}
