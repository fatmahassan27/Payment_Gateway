using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Application.DTOs.Webhook;

namespace PaymentService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentWebhookController : ControllerBase
    {
        [HttpPost("webhook")]
        public async Task<IActionResult> Receive([FromBody] KashierWebhookRequest request)
        {
            //var payment = await _context.PaymentTransactions.FirstOrDefaultAsync(x => x.OrderId == request.Data.MerchantOrderId);
            //if (payment == null)
            //    return NotFound();
            //payment.PaymentStatus = request.Data.Status;

            //payment.TransactionId = request.Data.TransactionId;
            //payment.PaymentMethod = request.Data.Method;
            //payment.Amount = request.Data.Amount;
            //payment.Currency = request.Data.Currency;

            //payment.UpdatedAt = DateTime.UtcNow;

            //await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
