using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.Common.Configurations
{
    public class KashierSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string MerchantId { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public string MerchantRedirect { get; set; } = string.Empty;
        public string WebhookUrl { get; set; } = string.Empty;
    }
}
