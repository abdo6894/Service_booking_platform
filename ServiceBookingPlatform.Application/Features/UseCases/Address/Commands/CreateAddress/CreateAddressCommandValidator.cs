using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Commands.CreateAddress
{
    public class CreateAddressCommandValidator : AbstractValidator<CreateAddressCommand>
    {
        public CreateAddressCommandValidator()
        {
            RuleFor(x => x.Street)
                .NotEmpty().WithMessage("Street is required")
                .MaximumLength(200);

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("City is required")
                .MaximumLength(100);

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required")
                .MaximumLength(100);

            RuleFor(x => x.ZipCode)
                .MaximumLength(20)
                .When(x => !string.IsNullOrEmpty(x.ZipCode));

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("Valid user is required");
        }
    }

}
