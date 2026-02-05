using MediatR;
using ServiceBookingPlatform.Application.Common.Pagination;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetAllService
{
    public record GetAllServicesQuery(int PageNumber = 1, int PageSize = 10) : IRequest<PagedResult<ServiceDto>>;
}
