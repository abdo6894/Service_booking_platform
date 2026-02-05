using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetServicesByProvider
{
    public class GetServicesByProviderQueryHandler : IRequestHandler<GetServicesByProviderQuery, List<ServiceDto>>
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public GetServicesByProviderQueryHandler(IServiceRepository serviceRepository, IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<List<ServiceDto>> Handle(GetServicesByProviderQuery request, CancellationToken cancellationToken)
        {
            var services = await _serviceRepository.GetByProviderAsync(request.ProviderId);
            return _mapper.Map<List<ServiceDto>>(services);
        }
    }
}
