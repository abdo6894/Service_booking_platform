using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetBookingsByCustomer
{
    public class GetBookingsByCustomerQueryHandler : IRequestHandler<GetBookingsByCustomerQuery, List<BookingDto>>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public GetBookingsByCustomerQueryHandler(IBookingRepository bookingRepository, IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<List<BookingDto>> Handle(GetBookingsByCustomerQuery request, CancellationToken cancellationToken)
        {
            var bookings = await _bookingRepository.GetByCustomerIdAsync(request.CustomerId);
            return _mapper.Map<List<BookingDto>>(bookings);
        }
    }
}
