using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.Service.Mapper
{
    public class ServiceMappingProfile : Profile
    {
        public ServiceMappingProfile()
        {
            CreateMap<Domain.Entities.Service, ServiceDto>();
        }
    }
}
