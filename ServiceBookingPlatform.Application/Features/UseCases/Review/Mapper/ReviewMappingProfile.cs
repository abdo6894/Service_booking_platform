using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs;

namespace ServiceBookingPlatform.Application.Features.Review.Mapper
{
    public class ReviewMappingProfile : Profile
    {
        public ReviewMappingProfile()
        {
            CreateMap<Domain.Entities.Review, ReviewDto>();
        }
    }
}
