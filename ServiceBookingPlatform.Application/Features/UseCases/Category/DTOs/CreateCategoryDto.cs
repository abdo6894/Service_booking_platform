using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBookingPlatform.Application.Features.UseCases.Category.DTOs
    {
        public class CreateCategoryDto
        {
            public string Name { get; set; }
            public string Description { get; set; }
            public string IconUrl { get; set; }
        }
    }

