using PaymentService.Application.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.Interfaces
{
    public interface IRefundService
    {
        Task<RefundResult> RefundAsync(int transactionId, decimal? amount);
    }
}
