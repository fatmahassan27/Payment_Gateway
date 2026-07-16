using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Application.DTOs.Webhook;
using PaymentService.Application.Interfaces;
using PaymentService.Domain.Enum;
using PaymentService.Infrastructure.Services;

namespace PaymentService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentWebhookController : ControllerBase
    {
        private readonly IPaymentTransactionRepository _paymentTransactionRepository;
        private readonly ISignatureValidator _signatureValidator;
        private readonly IConfiguration _configuration;

        public PaymentWebhookController(IPaymentTransactionRepository paymentTransactionRepository, ISignatureValidator signatureValidator,IConfiguration configuration  )
        {
            _paymentTransactionRepository = paymentTransactionRepository;
            _signatureValidator = signatureValidator;
            _configuration = configuration;
        }
        [HttpPost("webhook")]
        public async Task<IActionResult> Receive([FromBody] KashierWebhookRequest request)
        {
            Request.EnableBuffering();
            string requestBody;
            using (var reader = new StreamReader(Request.Body, leaveOpen: true))
            {
                requestBody = await reader.ReadToEndAsync();
                Request.Body.Position = 0;
            }
            var receivedSignature = Request.Headers["X-Kashier-Signature"].ToString();
            var secretKey = _configuration["Kashier:SecretKey"];
            var isValid = _signatureValidator.ValidateSignature(requestBody, receivedSignature, secretKey!);
            if (!isValid)
                return Unauthorized();

            if (!int.TryParse(request.Data.MerchantOrderId, out int orderId))
            {
                return BadRequest("Invalid Merchant Order Id.");
            }
            var transaction = await _paymentTransactionRepository.GetByOrderIdAsync(orderId);
            if (transaction == null)
            {
                return NotFound("Transaction not found.");
            }
            transaction.PaymentStatus  = request.Data.Status.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase)? PaymentStatus.Paid: PaymentStatus.Failed; transaction.TransactionId = request.Data.TransactionId;
            transaction.KashierOrderId = request.Data.KashierOrderId;
            transaction.PaymentMethod  = request.Data.Method;
            transaction.UpdatedDate    = DateTime.UtcNow;
            await _paymentTransactionRepository.UpdateAsync(transaction);
            return Ok();
        }
    }
}
