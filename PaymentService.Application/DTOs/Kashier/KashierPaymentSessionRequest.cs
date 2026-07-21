using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Kashier
{
    public class KashierPaymentSessionRequest
    {
        public string PaymentType { get; set; } = "credit";
        public string Amount { get; set; } = string.Empty;
        public string Currency { get; set; } = "EGP";
        public string Order { get; set; } = string.Empty;
        public string MerchantRedirect { get; set; } = string.Empty;
        public string MerchantId { get; set; } = string.Empty;
        public CustomerDto Customer { get; set; } = new();
    }
  
}
