namespace ServiceBookingPlatform.Application.Features.UseCases.Review.DTOs
{
    public class CreateReviewDto
    {
        public int Rating { get; set; }
        public string Comment { get; set; }
        public int ServiceId { get; set; }
        public int? BookingId { get; set; }
    }
}

