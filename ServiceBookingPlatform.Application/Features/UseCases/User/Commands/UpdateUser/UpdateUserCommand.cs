using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.User.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Commands.UpdateUse
{
    public record UpdateUserCommand : IRequest<UpdateUserDto>
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? Bio { get; set; }
        public decimal? HourlyRate { get; set; }
        public int? ExperienceYears { get; set; }
    }
}
