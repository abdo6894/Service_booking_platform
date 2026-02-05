using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Notification.DTOs;

namespace ServiceBookingPlatform.Application.Features.Notification.Mapper
{
    public class NotificationMappingProfile : Profile
    {
        public NotificationMappingProfile()
        {
            CreateMap<Domain.Entities.Notification, NotificationDto>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
        }
    }
}
