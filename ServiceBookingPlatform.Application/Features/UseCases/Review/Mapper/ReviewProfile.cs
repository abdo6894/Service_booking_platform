using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Mapper
{
    public class ReviewProfile : Profile
    {
        public ReviewProfile()
        {   
            CreateMap<ReviewDto,Domain.Entities.Review>().ReverseMap();
            CreateMap<CreateReviewDto, Domain.Entities.Review>().ReverseMap();
            CreateMap<UpdateReviewDto, Domain.Entities.Review>().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
