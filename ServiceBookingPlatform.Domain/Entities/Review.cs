namespace ServiceBookingPlatform.Domain.Entities
{
    public class Review : BaseEntity
    {
        public int Rating { get; set; } // من 1 إلى 5
        public string Comment { get; set; }

        // Foreign Keys
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }
        public int? BookingId { get; set; }

        // Navigation Properties
        public virtual User Customer { get; set; }
        public virtual Service Service { get; set; }
        public virtual Booking? Booking { get; set; }
    }
}