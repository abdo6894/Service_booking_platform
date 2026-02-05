using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Category.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Queries.GetCategoryById
{
    public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto>;
}
