using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Commands.RemoveService
{
    public record DeleteServiceCommand(int Id) : IRequest<bool>;

}
