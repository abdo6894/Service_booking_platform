using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Commands.UpdateAddress
{
    public record UpdateAddressCommand : IRequest<AddressDto>
    {
        public int Id { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public bool? IsPrimary { get; set; }
    }
}
