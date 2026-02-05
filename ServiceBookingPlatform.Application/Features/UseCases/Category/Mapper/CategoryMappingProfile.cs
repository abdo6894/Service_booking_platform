using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Category.DTOs;

namespace ServiceBookingPlatform.Application.Features.Category.Mapper
{
    public class CategoryMappingProfile : Profile
    {
        public CategoryMappingProfile()
        {
            CreateMap<Domain.Entities.Category, CategoryDto>();
        }
    }
}
