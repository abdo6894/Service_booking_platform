using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Queries.GetReviewsByServiceId
{
    public record GetReviewsByServiceIdQuery(int ServiceId) : IRequest<List<ReviewDto>>;
}
