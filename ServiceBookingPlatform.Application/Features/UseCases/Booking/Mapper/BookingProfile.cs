using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Mapper
{
    public class BookingProfile : Profile
    {
        public BookingProfile()
        {
            CreateMap< BookingDto, Domain.Entities.Booking>().ReverseMap();
            CreateMap<CreateBookingDto, Domain.Entities.Booking>().ReverseMap();
            CreateMap<UpdateBookingDto, Domain.Entities.Booking>().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
