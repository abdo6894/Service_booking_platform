namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos
{
    public class AddressDto
    {
        public int Id { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string? ZipCode { get; set; }
        public bool IsPrimary { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
