using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Commands.UpdateService
{
    public class UpdateServiceCommandHandler : IRequestHandler<UpdateServiceCommand, ServiceDto>
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public UpdateServiceCommandHandler(IServiceRepository serviceRepository, IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<ServiceDto> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
        {
            var service = await _serviceRepository.GetByIdAsync(request.Id);

            if (!string.IsNullOrEmpty(request.Title))
                service.Title = request.Title;
            if (!string.IsNullOrEmpty(request.Description))
                service.Description = request.Description;
            if (request.Price.HasValue)
                service.Price = request.Price.Value;
            if (request.DurationInMinutes.HasValue)
                service.DurationInMinutes = request.DurationInMinutes.Value;
            if (request.IsAvailable.HasValue)
                service.IsAvailable = request.IsAvailable.Value;

            service.UpdatedAt = DateTime.UtcNow;
            await _serviceRepository.UpdateAsync(service);

            return _mapper.Map<ServiceDto>(service);
        }
    }
}
