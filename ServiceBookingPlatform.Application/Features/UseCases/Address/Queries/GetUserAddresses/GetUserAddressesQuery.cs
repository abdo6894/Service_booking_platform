using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Queries.GetUserAddresses
{
    public record GetUserAddressesQuery(int UserId) : IRequest<List<AddressDto>>;

}
