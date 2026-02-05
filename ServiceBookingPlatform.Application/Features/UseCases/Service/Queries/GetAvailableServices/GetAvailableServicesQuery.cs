using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetAvailableServices
{
    public record GetAvailableServicesQuery() : IRequest<List<ServiceDto>>;


}
