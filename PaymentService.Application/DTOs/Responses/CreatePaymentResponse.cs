using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Responses
{
    public class CreatePaymentResponse
    {
        public bool Success { get; set; }

        public string PaymentUrl { get; set; } = string.Empty;

        public string SessionId { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}
