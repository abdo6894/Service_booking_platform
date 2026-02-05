using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Queries.GetAddressById
{
    public record GetAddressByIdQuery(int Id) : IRequest<AddressDto>;

}
