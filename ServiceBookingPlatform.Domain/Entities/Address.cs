namespace ServiceBookingPlatform.Domain.Entities
{
    public class Address : BaseEntity
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; } = "Egypt";
        public string? ZipCode { get; set; }
        public bool IsPrimary { get; set; } = false;

        // Foreign Key
        public int UserId { get; set; }

        // Navigation Property
        public virtual User User { get; set; }
    }
}