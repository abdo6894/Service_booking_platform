using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Queries.GetServiceById
{
    public class GetServiceByIdQueryHandler : IRequestHandler<GetServiceByIdQuery, ServiceDto>
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public GetServiceByIdQueryHandler(IServiceRepository serviceRepository, IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<ServiceDto> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
        {
            var service = await _serviceRepository.GetByIdAsync(request.Id);
            return _mapper.Map<ServiceDto>(service);
        }
    }
}
