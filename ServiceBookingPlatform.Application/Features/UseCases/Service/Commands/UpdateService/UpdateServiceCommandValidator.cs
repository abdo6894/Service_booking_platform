using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Commands.UpdateService
{
    public class UpdateServiceCommandValidator : AbstractValidator<UpdateServiceCommand>
    {
        public UpdateServiceCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid service ID");

            RuleFor(x => x.Title)
                .MaximumLength(200)
                .When(x => !string.IsNullOrEmpty(x.Title));

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .LessThan(1000000)
                .When(x => x.Price.HasValue);

            RuleFor(x => x.DurationInMinutes)
                .GreaterThan(0)
                .LessThanOrEqualTo(1440)
                .When(x => x.DurationInMinutes.HasValue);
        }
    }
}
