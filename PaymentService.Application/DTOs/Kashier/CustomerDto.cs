using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Kashier
{
    public class CustomerDto
    {
        public string Email { get; set; } = string.Empty;

        public string Reference { get; set; } = string.Empty;
    }
}
