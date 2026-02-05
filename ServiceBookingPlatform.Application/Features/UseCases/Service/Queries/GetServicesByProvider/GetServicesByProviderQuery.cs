using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetServicesByProvider
{
    public record GetServicesByProviderQuery(int ProviderId) : IRequest<List<ServiceDto>>;
}
