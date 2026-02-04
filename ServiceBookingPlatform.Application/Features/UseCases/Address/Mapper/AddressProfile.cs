using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Mapper
{
    public class AddressProfile : Profile
    {
        public AddressProfile()
        {
            CreateMap<AddressDto, Domain.Entities.Address>().ReverseMap();
            CreateMap<CreateAddressDto, Domain.Entities.Address>().ReverseMap();
            CreateMap<UpdateAddressDto, Domain.Entities.Address>().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }


}
