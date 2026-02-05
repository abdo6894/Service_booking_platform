using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Commands.CreateService
{
    public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, ServiceDto>
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public CreateServiceCommandHandler(IServiceRepository serviceRepository, IMapper mapper)
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<ServiceDto> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
        {
            var service = new Domain.Entities.Service
            {
                Title = request.Title,
                Description = request.Description,
                Price = request.Price,
                DurationInMinutes = request.DurationInMinutes,
                CategoryId = request.CategoryId,
                ProviderId = request.ProviderId,
                IsAvailable = true,
                CreatedAt = DateTime.UtcNow
            };

            await _serviceRepository.AddAsync(service);
            return _mapper.Map<ServiceDto>(service);
        }
    }
}
