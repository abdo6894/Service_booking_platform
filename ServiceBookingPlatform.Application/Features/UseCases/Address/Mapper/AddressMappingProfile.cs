using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos;

namespace ServiceBookingPlatform.Application.Features.Address.Mapper
{
    public class AddressMappingProfile : Profile
    {
        public AddressMappingProfile()
        {
            CreateMap<Domain.Entities.Address, AddressDto>();
        }
    }
}
