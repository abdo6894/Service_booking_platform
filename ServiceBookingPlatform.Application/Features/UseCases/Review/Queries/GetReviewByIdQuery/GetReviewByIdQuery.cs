using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Queries.GetReviewByIdQuery
{
    public record GetReviewByIdQuery(int Id) : IRequest<ReviewDto>;
}
