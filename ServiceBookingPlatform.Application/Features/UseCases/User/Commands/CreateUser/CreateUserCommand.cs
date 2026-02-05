using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.User.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Commands.CreateUser
{
    public record CreateUserCommand : IRequest<UserDto>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public int Role { get; set; }
    }




}

