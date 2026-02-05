using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.User.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Mapper
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {

            CreateMap<UserDto, Domain.Entities.User>().ReverseMap();

            CreateMap<CreateUserDto, Domain.Entities.User>().ReverseMap();

            CreateMap<UpdateUserDto, Domain.Entities.User>().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}