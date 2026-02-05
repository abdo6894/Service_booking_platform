using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Commands.RemoveAddress
{
    public class DeleteAddressCommandValidator : AbstractValidator<DeleteAddressCommand>
    {
        public DeleteAddressCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid address ID");
        }
    }
}
