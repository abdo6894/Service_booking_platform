using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Commands.RemoveUser
{
    public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
    {
        public DeleteUserCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid user ID");
        }
    }
}
