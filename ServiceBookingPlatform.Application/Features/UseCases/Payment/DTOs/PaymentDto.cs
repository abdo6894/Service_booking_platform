using System;
using System.Collections.Generic;
using System.Text;


namespace ServiceBookingPlatform.Application.Features.UseCases.Payment.DTOs
    {

        public class PaymentDto
        {
            public int Id { get; set; }
            public decimal Amount { get; set; }
            public string Currency { get; set; }
            public string PaymentMethod { get; set; }
            public string Status { get; set; }
            public string? TransactionId { get; set; }
            public int BookingId { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }

