using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Commands.RemoveReivew
{
    public record DeleteReviewCommand(int Id) : IRequest<bool>;

}
