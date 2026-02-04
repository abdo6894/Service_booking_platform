using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "EGP";
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string? TransactionId { get; set; }

        // Foreign Key
        public int BookingId { get; set; }

        // Navigation Property
        public virtual Booking Booking { get; set; }
    }
}