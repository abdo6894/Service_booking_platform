using FluentValidation;

namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.Commands.UpdatePaymentStatues
{
    public class UpdatePaymentStatusCommandValidator : AbstractValidator<UpdatePaymentStatusCommand>
    {
        public UpdatePaymentStatusCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid payment ID");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid payment status");
        }
    }
}
