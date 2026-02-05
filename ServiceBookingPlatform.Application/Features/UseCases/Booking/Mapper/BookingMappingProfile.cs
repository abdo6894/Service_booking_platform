using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;

namespace ServiceBookingPlatform.Application.Features.Booking.Mapper
{
    public class BookingMappingProfile : Profile
    {
        public BookingMappingProfile()
        {
            CreateMap<Domain.Entities.Booking, BookingDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
