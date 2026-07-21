using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Webhook
{
    public class TransactionResponseMessage
    {
        public string En { get; set; } = string.Empty;
        public string Ar { get; set; } = string.Empty;
    }
}
