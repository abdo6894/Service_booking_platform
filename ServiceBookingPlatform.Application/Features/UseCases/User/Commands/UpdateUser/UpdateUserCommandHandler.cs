using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.User.DTOs;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.User.Commands.UpdateUse
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UpdateUserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UpdateUserCommandHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UpdateUserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);

            if (!string.IsNullOrEmpty(request.FirstName))
                user.FirstName = request.FirstName;
            if (!string.IsNullOrEmpty(request.LastName))
                user.LastName = request.LastName;
            if (!string.IsNullOrEmpty(request.PhoneNumber))
                user.PhoneNumber = request.PhoneNumber;
            if (!string.IsNullOrEmpty(request.ProfileImageUrl))
                user.ProfileImageUrl = request.ProfileImageUrl;
            if (!string.IsNullOrEmpty(request.Bio))
                user.Bio = request.Bio;
            if (request.HourlyRate.HasValue)
                user.HourlyRate = request.HourlyRate;
            if (request.ExperienceYears.HasValue)
                user.ExperienceYears = request.ExperienceYears;

            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            return _mapper.Map<UpdateUserDto>(user);
        }
    }
}
