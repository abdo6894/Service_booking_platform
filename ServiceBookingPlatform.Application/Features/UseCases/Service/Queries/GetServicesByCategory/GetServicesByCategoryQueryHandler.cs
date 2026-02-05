using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetServicesByCategory
{
    public class GetServicesByCategoryQueryHandler : IRequestHandler<GetServicesByCategoryQuery, List<ServiceDto>>
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public GetServicesByCategoryQueryHandler(IServiceRepository serviceRepository, IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<List<ServiceDto>> Handle(GetServicesByCategoryQuery request, CancellationToken cancellationToken)
        {
            var services = await _serviceRepository.GetByCategoryAsync(request.CategoryId);
            return _mapper.Map<List<ServiceDto>>(services);
        }
    }
}
