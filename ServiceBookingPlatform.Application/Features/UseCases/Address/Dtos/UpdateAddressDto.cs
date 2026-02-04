// 2. UpdateAddressDto.cs (مشترك)
namespace ServiceBookingPlatform.Application.Features.UseCases.Address.Dtos
{
    public class UpdateAddressDto
    {
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public bool? IsPrimary { get; set; }
        public string? Label { get; set; }
    }

}
