using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetBookingsByStatus
{
    public class GetBookingsByStatusQueryHandler : IRequestHandler<GetBookingsByStatusQuery, List<BookingDto>>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public GetBookingsByStatusQueryHandler(IBookingRepository bookingRepository, IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<List<BookingDto>> Handle(GetBookingsByStatusQuery request, CancellationToken cancellationToken)
        {
            var bookings = await _bookingRepository.GetByStatusAsync(request.Status);
            return _mapper.Map<List<BookingDto>>(bookings);
        }
    }
}
