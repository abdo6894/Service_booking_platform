using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }

        // Foreign Key
        public int UserId { get; set; }

        // Navigation Property
        public virtual User User { get; set; }
    }
}