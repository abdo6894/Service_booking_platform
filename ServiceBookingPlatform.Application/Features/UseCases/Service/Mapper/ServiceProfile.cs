using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Mapper
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<ServiceDto, Domain.Entities.Service>().ReverseMap();
            CreateMap<CreateServiceDto, Domain.Entities.Service>().ReverseMap();
            CreateMap<UpdateServiceDto, Domain.Entities.Service>().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
