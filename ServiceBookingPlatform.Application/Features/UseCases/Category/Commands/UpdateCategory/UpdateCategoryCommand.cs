using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Category.DTOs;

namespace ServiceBookingPlatform.Application.Features.Category.Commands
{
    public record UpdateCategoryCommand : IRequest<CategoryDto>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? IconUrl { get; set; }
    }
}
