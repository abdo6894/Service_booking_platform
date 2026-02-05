using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Common.Pagination;
using ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.Queries.GetAllBookings
{
    public class GetAllBookingsQueryHandler : IRequestHandler<GetAllBookingsQuery, PagedResult<BookingDto>>
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public GetAllBookingsQueryHandler(IBookingRepository bookingRepository, IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<BookingDto>> Handle(GetAllBookingsQuery request, CancellationToken cancellationToken)
        {
            var (items, totalCount) = await _bookingRepository.GetPagedAsync(request.PageNumber, request.PageSize);

            return new PagedResult<BookingDto>
            {
                Items = _mapper.Map<List<BookingDto>>(items),
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
