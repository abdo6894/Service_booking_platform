using System;
using System.Collections.Generic;
using System.Text;

    namespace ServiceBookingPlatform.Application.Features.UseCases.User.DTOs
    {

        public class UserDto
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string? ProfileImageUrl { get; set; }
            public string Role { get; set; }
            public string? Bio { get; set; }
            public decimal? HourlyRate { get; set; }
            public int? ExperienceYears { get; set; }
            public DateTime CreatedAt { get; set; }
        
        }
}
