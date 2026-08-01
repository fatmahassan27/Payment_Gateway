using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PaymentService.Application.DTOs.Webhook;
using PaymentService.Application.Interfaces;
using PaymentService.Domain.Enum;
using PaymentService.Infrastructure.Services;
using System.Diagnostics;
using System.Text.Json;

namespace PaymentService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("webhook")]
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
        public async Task<IActionResult> Receive([FromBody] KashierWebhookRequest request, [FromHeader(Name = "X-Kashier-Signature")] string? signature)
        {
            
            Request.Body.Position = 0;
            string requestBody;
            using (var reader = new StreamReader(Request.Body, leaveOpen: true))
            {
                requestBody = await reader.ReadToEndAsync();
            }
            if (string.IsNullOrWhiteSpace(requestBody))
                return BadRequest("Empty webhook body.");

            var receivedSignature = signature ?? string.Empty;
            var secretKey = _configuration["Kashier:SecretKey"];
            var isValid = _signatureValidator.ValidateSignature(requestBody, receivedSignature, secretKey!);

            if (!isValid)
                return Unauthorized();

            if (request?.Data == null)
                return BadRequest("Malformed webhook payload.");

            if (!int.TryParse(request.Data.MerchantOrderId, out int orderId))
            {
                return BadRequest("Invalid Merchant Order Id.");
            }
            var transaction = await _paymentTransactionRepository.GetByOrderIdAsync(orderId);
            if (transaction == null)
            {
                return NotFound("Transaction not found.");
            }
            var rowsAffected = await _paymentTransactionRepository.TryApplyWebhookUpdateAsync(
               orderId,
               request.Data.TransactionId,
               MapPaymentStatus(request.Data.Status),
               request.Data.KashierOrderId,
               request.Data.Method);

            if (rowsAffected == 0)
            {
                return Ok("Webhook already processed.");
            }
           
            return Ok();
        }
        private static PaymentStatus MapPaymentStatus(string status)
        {
            return status.ToUpperInvariant() switch
            {
                "SUCCESS" => PaymentStatus.Paid,
                "FAILED" => PaymentStatus.Failed,
                "PENDING" => PaymentStatus.Pending,
                "CANCELLED" => PaymentStatus.Cancelled,
                _ => PaymentStatus.Pending
            };
        }
       
    }
}
