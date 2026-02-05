using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Commands.UpdateAddress
{
    public class UpdateAddressCommandHandler : IRequestHandler<UpdateAddressCommand, AddressDto>
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IMapper _mapper;

        public UpdateAddressCommandHandler(IAddressRepository addressRepository, IMapper mapper)
        {
            _addressRepository = addressRepository;
            _mapper = mapper;
        }

        public async Task<AddressDto> Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
        {
            var address = await _addressRepository.GetByIdAsync(request.Id);

            if (!string.IsNullOrEmpty(request.Street))
                address.Street = request.Street;
            if (!string.IsNullOrEmpty(request.City))
                address.City = request.City;
            if (!string.IsNullOrEmpty(request.Country))
                address.Country = request.Country;
            if (!string.IsNullOrEmpty(request.ZipCode))
                address.ZipCode = request.ZipCode;
            if (request.IsPrimary.HasValue)
                address.IsPrimary = request.IsPrimary.Value;

            address.UpdatedAt = DateTime.UtcNow;
            await _addressRepository.UpdateAsync(address);

            return _mapper.Map<AddressDto>(address);
        }
    }
}
