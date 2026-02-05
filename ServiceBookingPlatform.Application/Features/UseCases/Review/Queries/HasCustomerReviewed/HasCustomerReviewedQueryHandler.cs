using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs;
using ServiceBookingPlatform.Application.Features.UseCases.Review.Queries.GetReviewsByServiceId;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Queries.HasCustomerReviewed
{
    public class GetReviewsByServiceIdQueryHandler : IRequestHandler<GetReviewsByServiceIdQuery, List<ReviewDto>>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;

        public GetReviewsByServiceIdQueryHandler(IReviewRepository reviewRepository, IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
        }

        public async Task<List<ReviewDto>> Handle(GetReviewsByServiceIdQuery request, CancellationToken cancellationToken)
        {
            var reviews = await _reviewRepository.GetByServiceIdAsync(request.ServiceId);
            return _mapper.Map<List<ReviewDto>>(reviews);
        }
    }
}
