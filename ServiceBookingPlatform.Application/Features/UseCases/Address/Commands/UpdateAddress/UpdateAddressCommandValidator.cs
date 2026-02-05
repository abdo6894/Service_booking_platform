using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Commands.UpdateAddress
{
    public class UpdateAddressCommandValidator : AbstractValidator<UpdateAddressCommand>
    {
        public UpdateAddressCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid address ID");

            RuleFor(x => x.Street)
                .MaximumLength(200)
                .When(x => !string.IsNullOrEmpty(x.Street));

            RuleFor(x => x.City)
                .MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.City));

            RuleFor(x => x.Country)
                .MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.Country));

            RuleFor(x => x.ZipCode)
                .MaximumLength(20)
                .When(x => !string.IsNullOrEmpty(x.ZipCode));
        }
    }
}
