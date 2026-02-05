using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Commands.RemoveUser
{
    public record DeleteUserCommand(int Id) : IRequest<bool>;
}
