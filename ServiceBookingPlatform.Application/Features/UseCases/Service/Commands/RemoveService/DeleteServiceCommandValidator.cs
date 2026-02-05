using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Service.Commands.RemoveService
{
    public class DeleteServiceCommandValidator : AbstractValidator<DeleteServiceCommand>
    {
        public DeleteServiceCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid service ID");
        }
    }
}
