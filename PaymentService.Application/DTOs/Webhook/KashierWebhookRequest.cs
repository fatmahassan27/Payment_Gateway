using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Webhook
{
    public class KashierWebhookRequest
    {
        public string Event { get; set; } = string.Empty;
        public KashierWebhookData Data { get; set; } = new();
    }
}
