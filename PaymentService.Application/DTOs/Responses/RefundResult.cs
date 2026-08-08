using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Responses
{
    public class RefundResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
