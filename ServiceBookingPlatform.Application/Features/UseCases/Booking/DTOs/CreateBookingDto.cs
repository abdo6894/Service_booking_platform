using System;
using System.Collections.Generic;
using System.Text;


namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs
    {
        public class CreateBookingDto
        {
            public int ServiceId { get; set; }
            public DateTime BookingDate { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public string? Location { get; set; }
            public string? Notes { get; set; }
        }
    
}
