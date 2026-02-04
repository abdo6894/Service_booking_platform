using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? ProfileImageUrl { get; set; }

        public UserRole Role { get; set; } = UserRole.Customer;


        public string? Bio { get; set; }
        public decimal? HourlyRate { get; set; }
        public int? ExperienceYears { get; set; }

        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
        public virtual ICollection<Booking> BookingsAsCustomer { get; set; } = new List<Booking>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
        public virtual ICollection<Review> ReviewsWritten { get; set; } = new List<Review>();
    }
}