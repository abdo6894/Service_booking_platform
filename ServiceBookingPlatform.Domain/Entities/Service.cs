namespace ServiceBookingPlatform.Domain.Entities
{
    public class Service : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }
        public bool IsAvailable { get; set; } = true;

        // Foreign Keys
        public int ProviderId { get; set; }
        public int CategoryId { get; set; }

        // Navigation Properties
        public virtual User Provider { get; set; }
        public virtual Category Category { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}