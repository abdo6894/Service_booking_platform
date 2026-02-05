using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs;

namespace ServiceBookingPlatform.Application.Features.Payment.Mapper
{
    public class PaymentMappingProfile : Profile
    {
        public PaymentMappingProfile()
        {
            CreateMap<Domain.Entities.Payment, PaymentDto>()
                .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod.ToString()))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
