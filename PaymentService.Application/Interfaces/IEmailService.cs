using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendPaymentConfirmationAsync(string toEmail, int orderId, decimal amount, string currency);
    }
}
