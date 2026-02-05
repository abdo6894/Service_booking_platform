using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Commands.CreateReviwe
{
    public record CreateReviewCommand : IRequest<ReviewDto>
    {
        public int Rating { get; set; }
        public string Comment { get; set; }
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }
        public int? BookingId { get; set; }
    }
}
