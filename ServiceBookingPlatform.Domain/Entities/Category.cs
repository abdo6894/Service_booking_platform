namespace ServiceBookingPlatform.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }

        // العلاقات
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    }
}