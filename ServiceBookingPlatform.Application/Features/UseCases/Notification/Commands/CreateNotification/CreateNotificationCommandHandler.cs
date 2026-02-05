using AutoMapper;
using MediatR;
using ServiceBookingPlatform.Application.Features.UseCases.Notification.DTOs;
using ServiceBookingPlatform.Domain.Enums;
using ServiceBookingPlatform.Domain.Interfaces;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.Commands.CreateNotification
{
    public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, NotificationDto>
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;

        public CreateNotificationCommandHandler(INotificationRepository notificationRepository, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _mapper = mapper;
        }

        public async Task<NotificationDto> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
        {
            var notification = new Domain.Entities.Notification
            {
                Title = request.Title,
                Message = request.Message,
                Type = (NotificationType)request.Type,
                UserId = request.UserId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _notificationRepository.AddAsync(notification);
            return _mapper.Map<NotificationDto>(notification);
        }
    }
}
