using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Commands.CreateAddress
{
    public class CreateAddressCommandHandler : IRequestHandler<CreateAddressCommand, AddressDto>
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IMapper _mapper;

        public CreateAddressCommandHandler(IAddressRepository addressRepository, IMapper mapper)
        {
            _addressRepository = addressRepository;
            _mapper = mapper;
        }

        public async Task<AddressDto> Handle(CreateAddressCommand request, CancellationToken cancellationToken)
        {
            var address = new Domain.Entities.Address
            {
                Street = request.Street,
                City = request.City,
                Country = request.Country,
                ZipCode = request.ZipCode,
                IsPrimary = request.IsPrimary,
                UserId = request.UserId,
                CreatedAt = DateTime.UtcNow
            };

            await _addressRepository.AddAsync(address);
            return _mapper.Map<AddressDto>(address);
        }
    }

}
