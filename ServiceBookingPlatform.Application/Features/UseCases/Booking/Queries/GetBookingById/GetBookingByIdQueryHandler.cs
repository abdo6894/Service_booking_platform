using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetBookingById
{
    public class GetBookingByIdQueryHandler : IRequestHandler<GetBookingByIdQuery, BookingDto>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public GetBookingByIdQueryHandler(IBookingRepository bookingRepository, IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<BookingDto> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
        {
            var booking = await _bookingRepository.GetByIdAsync(request.Id);
            return _mapper.Map<BookingDto>(booking);
        }
    }
}
