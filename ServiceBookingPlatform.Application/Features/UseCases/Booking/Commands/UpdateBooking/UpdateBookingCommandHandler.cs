using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Commands.UpdateBooking
{
    public class UpdateBookingCommandHandler : IRequestHandler<UpdateBookingCommand, BookingDto>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public UpdateBookingCommandHandler(IBookingRepository bookingRepository, IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<BookingDto> Handle(UpdateBookingCommand request, CancellationToken cancellationToken)
        {
            var booking = await _bookingRepository.GetByIdAsync(request.Id);

            if (request.StartTime.HasValue)
                booking.StartTime = request.StartTime.Value;
            if (request.EndTime.HasValue)
                booking.EndTime = request.EndTime.Value;
            if (!string.IsNullOrEmpty(request.Notes))
                booking.Notes = request.Notes;

            booking.UpdatedAt = DateTime.UtcNow;
            await _bookingRepository.UpdateAsync(booking);

            return _mapper.Map<BookingDto>(booking);
        }
    }
}
