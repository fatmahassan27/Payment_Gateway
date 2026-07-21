using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Webhook
{
    public class MerchantDetails
    {
        public string MCC { get; set; } = string.Empty;
        public string BusinessIndustry { get; set; } = string.Empty;
        public string MerchantId { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
    }
}
