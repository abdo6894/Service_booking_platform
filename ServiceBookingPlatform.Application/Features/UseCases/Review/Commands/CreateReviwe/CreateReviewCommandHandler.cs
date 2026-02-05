using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Review.Commands.CreateReviwe
{
    public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, ReviewDto>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;

        public CreateReviewCommandHandler(IReviewRepository reviewRepository, IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
        }

        public async Task<ReviewDto> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
        {
            var hasReviewed = await _reviewRepository.HasCustomerReviewedAsync(request.CustomerId, request.ServiceId);
            if (hasReviewed)
                throw new InvalidOperationException("You have already reviewed this service");

            var review = new Domain.Entities.Review
            {
                Rating = request.Rating,
                Comment = request.Comment,
                CustomerId = request.CustomerId,
                ServiceId = request.ServiceId,
                BookingId = request.BookingId,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(review);
            return _mapper.Map<ReviewDto>(review);
        }
    }
}
