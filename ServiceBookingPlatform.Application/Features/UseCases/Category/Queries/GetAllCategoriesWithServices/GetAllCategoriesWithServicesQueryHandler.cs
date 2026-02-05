using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Category.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Queries.GetAllCategoriesWithServices
{
    public class GetAllCategoriesWithServicesQueryHandler : IRequestHandler<GetAllCategoriesWithServicesQuery, List<CategoryDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public GetAllCategoriesWithServicesQueryHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<List<CategoryDto>> Handle(GetAllCategoriesWithServicesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllWithServicesAsync();
            return _mapper.Map<List<CategoryDto>>(categories);
        }
    }
}
