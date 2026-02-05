using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Commands.UpdateUse
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid user ID");

            RuleFor(x => x.FirstName)
                .MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.FirstName));

            RuleFor(x => x.LastName)
                .MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.LastName));

            RuleFor(x => x.PhoneNumber)
                .Matches(@"^(\+201|01)[0-2,5]{1}[0-9]{8}$")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

            RuleFor(x => x.HourlyRate)
                .GreaterThan(0)
                .When(x => x.HourlyRate.HasValue);

            RuleFor(x => x.ExperienceYears)
                .GreaterThanOrEqualTo(0)
                .LessThanOrEqualTo(50)
                .When(x => x.ExperienceYears.HasValue);
        }
    }
}
