using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Mapper
{
    public class PaymentProfile : Profile
    {
        public PaymentProfile()
        {
            CreateMap<PaymentDto, Domain.Entities.Payment>().ReverseMap();
            CreateMap<CreatePaymentDto, Domain.Entities.Payment>().ReverseMap();
        }
    }
}
