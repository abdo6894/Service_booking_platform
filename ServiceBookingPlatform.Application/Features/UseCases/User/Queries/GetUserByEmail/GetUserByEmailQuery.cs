using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.User.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Queries.GetUserByEmail
{
    public record GetUserByEmailQuery(string Email) : IRequest<UserDto?>;
}
