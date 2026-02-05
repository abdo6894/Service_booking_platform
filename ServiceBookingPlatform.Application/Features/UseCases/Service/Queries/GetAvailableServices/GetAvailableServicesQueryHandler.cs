using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetAvailableServices
{
    public class GetAvailableServicesQueryHandler : IRequestHandler<GetAvailableServicesQuery, List<ServiceDto>>
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public GetAvailableServicesQueryHandler(IServiceRepository serviceRepository, IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<List<ServiceDto>> Handle(GetAvailableServicesQuery request, CancellationToken cancellationToken)
        {
            var services = await _serviceRepository.GetAvailableServicesAsync();
            return _mapper.Map<List<ServiceDto>>(services);
        }
    }
}
