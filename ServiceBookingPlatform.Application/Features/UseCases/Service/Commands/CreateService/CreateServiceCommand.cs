using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Commands.CreateService
{
    // Create Service Command
    public record CreateServiceCommand : IRequest<ServiceDto>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }
        public int CategoryId { get; set; }
        public int ProviderId { get; set; }
    }
}
