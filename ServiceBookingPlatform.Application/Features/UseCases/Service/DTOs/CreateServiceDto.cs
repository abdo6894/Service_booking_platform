namespace ServiceBookingPlatform.Application.Features.UseCases.Service.DTOs
{
    public class CreateServiceDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationInMinutes { get; set; }
        public int CategoryId { get; set; }
    }

}
