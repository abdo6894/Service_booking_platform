using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.User.DTOs;

namespace ServiceBookingPlatform.Application.Features.User.Mapper
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<Domain.Entities.User, UserDto>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));
        }
    }
}
