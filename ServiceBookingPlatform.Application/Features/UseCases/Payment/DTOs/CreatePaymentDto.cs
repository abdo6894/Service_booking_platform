namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs
    {
        public class CreatePaymentDto
        {
            public decimal Amount { get; set; }
            public string PaymentMethod { get; set; }
            public int BookingId { get; set; }
        }
    
    
}
