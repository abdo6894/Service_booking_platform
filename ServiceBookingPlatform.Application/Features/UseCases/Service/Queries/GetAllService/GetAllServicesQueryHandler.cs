using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Common.Pagination;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetAllService
{
    public class GetAllServicesQueryHandler : IRequestHandler<GetAllServicesQuery, PagedResult<ServiceDto>>
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public GetAllServicesQueryHandler(IServiceRepository serviceRepository, IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<ServiceDto>> Handle(GetAllServicesQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _serviceRepository.GetPagedAsync(request.PageNumber, request.PageSize);

            return new PagedResult<ServiceDto>
            {
                Items = _mapper.Map<List<ServiceDto>>(items),
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
