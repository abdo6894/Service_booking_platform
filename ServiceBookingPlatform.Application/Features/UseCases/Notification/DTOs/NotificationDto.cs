namespace ServiceBookingPlatform.Application.Features.UseCases.Notification.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
