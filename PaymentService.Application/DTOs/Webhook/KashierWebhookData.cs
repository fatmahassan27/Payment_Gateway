using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Webhook
{
    public class KashierWebhookData
    {
        public string MerchantOrderId { get; set; } = string.Empty;

        public string KashierOrderId { get; set; } = string.Empty;

        public string OrderReference { get; set; } = string.Empty;

        public string TransactionId { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Method { get; set; } = string.Empty;

        public DateTime CreationDate { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; } = string.Empty;

        public string TransactionResponseCode { get; set; } = string.Empty;

        public TransactionResponseMessage TransactionResponseMessage { get; set; } = new();

        public string Channel { get; set; } = string.Empty;

        public MerchantDetails MerchantDetails { get; set; } = new();
    }
}
