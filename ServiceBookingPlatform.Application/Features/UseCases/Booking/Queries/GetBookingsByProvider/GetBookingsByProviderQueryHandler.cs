using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetBookingsByProvider
{
    public class GetBookingsByProviderQueryHandler : IRequestHandler<GetBookingsByProviderQuery, List<BookingDto>>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public GetBookingsByProviderQueryHandler(IBookingRepository bookingRepository, IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<List<BookingDto>> Handle(GetBookingsByProviderQuery request, CancellationToken cancellationToken)
        {
            var bookings = await _bookingRepository.GetByProviderIdAsync(request.ProviderId);
            return _mapper.Map<List<BookingDto>>(bookings);
        }
    }
}
