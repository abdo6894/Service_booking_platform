using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Category.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Mapper
{
    public class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            CreateMap< CategoryDto, Domain.Entities.Category>().ReverseMap();
            CreateMap<CreateCategoryDto, Domain.Entities.Category>().ReverseMap();
            CreateMap<UpdateCategoryDto, Domain.Entities.Category>().ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
