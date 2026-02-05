using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetServiceById
{
    public record GetServiceByIdQuery(int Id) : IRequest<ServiceDto>;
}
