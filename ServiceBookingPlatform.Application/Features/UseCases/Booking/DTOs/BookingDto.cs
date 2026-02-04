namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs
    {
        public class BookingDto
        {
            public int Id { get; set; }
            public DateTime BookingDate { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public string Status { get; set; }
            public string? Notes { get; set; }
            public string? Location { get; set; }
            public decimal? TotalPrice { get; set; }
            public int CustomerId { get; set; }
            public int ServiceId { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }

