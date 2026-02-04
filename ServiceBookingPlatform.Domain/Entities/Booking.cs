using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public DateTime BookingDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public string? Notes { get; set; }

        // الموقع إذا كانت الخدمة في موقع العميل
        public string? Location { get; set; }
        public decimal? TotalPrice { get; set; }

        // Foreign Keys
        public int CustomerId { get; set; }
        public int ServiceId { get; set; }

        // Navigation Properties
        public virtual User Customer { get; set; }
        public virtual Service Service { get; set; }
        public virtual Payment? Payment { get; set; }
        public virtual Review? Review { get; set; }

        // Helper Method
        public bool CanBeCancelled()
        {
            var now = DateTime.UtcNow;
            var hoursBeforeBooking = (StartTime - now).TotalHours;
            return Status == BookingStatus.Cancelled && hoursBeforeBooking > 24;
        }
    }
}