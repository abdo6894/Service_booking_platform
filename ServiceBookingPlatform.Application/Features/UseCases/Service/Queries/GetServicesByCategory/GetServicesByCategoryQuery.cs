using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetServicesByCategory
{
    public record GetServicesByCategoryQuery(int CategoryId) : IRequest<List<ServiceDto>>;
}
