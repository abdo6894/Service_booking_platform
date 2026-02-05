using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.Category.Commands;
using ServiceBookingPlatform.Application.Features.UseCases.Category.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Commands.UpdateCategory
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<CategoryDto> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);

            if (!string.IsNullOrEmpty(request.Name))
                category.Name = request.Name;
            if (!string.IsNullOrEmpty(request.Description))
                category.Description = request.Description;
            if (!string.IsNullOrEmpty(request.IconUrl))
                category.IconUrl = request.IconUrl;

            category.UpdatedAt = DateTime.UtcNow;
            await _categoryRepository.UpdateAsync(category);

            return _mapper.Map<CategoryDto>(category);
        }
    }
}
