using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs
{
    public class PaymentSummary
    {
        public decimal TotalRevenue { get; set; }
        public int PaidCount { get; set; }
        public int FailedCount { get; set; }
        public int PendingCount { get; set; }
        public int RefundedCount { get; set; }
        public int CancelledCount { get; set; }
    }
}
