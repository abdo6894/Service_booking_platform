using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Commands.UpdateService
{
    // Update Service Command
    public record UpdateServiceCommand : IRequest<ServiceDto>
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? DurationInMinutes { get; set; }
        public bool? IsAvailable { get; set; }
    }
}
