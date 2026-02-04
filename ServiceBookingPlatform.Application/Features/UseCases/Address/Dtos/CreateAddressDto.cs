// 2. CreateAddressDto.cs (مشترك)
namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos
{
    public class CreateAddressDto
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; } = "Egypt";
        public string? ZipCode { get; set; }
        public bool IsPrimary { get; set; }
        public string? Label { get; set; }
    }

}
