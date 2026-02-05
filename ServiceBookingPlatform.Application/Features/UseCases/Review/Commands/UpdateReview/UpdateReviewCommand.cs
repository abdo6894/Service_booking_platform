using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Commands.UpdateReview
{
    public record UpdateReviewCommand : IRequest<ReviewDto>
    {
        public int Id { get; set; }
        public int? Rating { get; set; }
        public string? Comment { get; set; }
    }
}
