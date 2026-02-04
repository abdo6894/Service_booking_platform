namespace ServiceBookingPlatform.Application.Features.UseCases.Booking.DTOs
    {
        public class UpdateBookingDto
        {
            public DateTime? StartTime { get; set; }
            public DateTime? EndTime { get; set; }
            public string? Status { get; set; }
            public string? Notes { get; set; }
            public string? CancellationReason { get; set; }
        
    }
}
