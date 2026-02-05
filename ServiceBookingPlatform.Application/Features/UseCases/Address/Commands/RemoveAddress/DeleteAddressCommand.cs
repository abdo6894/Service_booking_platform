using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Commands.RemoveAddress
{
    public record DeleteAddressCommand(int Id) : IRequest<bool>;

}
