using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Commands.CreateAddress
{
    public record CreateAddressCommand : IRequest<AddressDto>
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; } = "Egypt";
        public string? ZipCode { get; set; }
        public bool IsPrimary { get; set; }
        public int UserId { get; set; }
    }
}
