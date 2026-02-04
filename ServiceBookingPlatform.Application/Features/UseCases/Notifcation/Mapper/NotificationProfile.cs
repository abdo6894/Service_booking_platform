using AutoMapper;
using ServiceBookingPlatform.Application.Features.UseCases.Notifcation.Dtos;
using ServiceBookingPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBookingPlatform.Application.Features.UseCases.Notifcation.Mapper
{
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            CreateMap<Notification, NotificationDto>();
            CreateMap<CreateNotificationDto, Notification>();
        }
    }
}
