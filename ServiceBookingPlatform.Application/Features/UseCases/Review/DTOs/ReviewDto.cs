namespace ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs
{

        public class ReviewDto
        {
            public int Id { get; set; }
            public int Rating { get; set; }
            public string Comment { get; set; }
            public int CustomerId { get; set; }
            public int ServiceId { get; set; }
            public int? BookingId { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    
}
