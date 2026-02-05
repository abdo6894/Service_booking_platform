using MediatR;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Queries.HasCustomerReviewed
{
    public record HasCustomerReviewedQuery(int CustomerId, int ServiceId) : IRequest<bool>;

}
