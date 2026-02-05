using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Category.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.Queries.GetAllCategoriesWithServices
{
    public record GetAllCategoriesWithServicesQuery() : IRequest<List<CategoryDto>>;

}
