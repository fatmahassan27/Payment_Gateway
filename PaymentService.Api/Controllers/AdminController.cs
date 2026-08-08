using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PaymentService.Application.DTOs;
using PaymentService.Application.DTOs.Requests;
using PaymentService.Application.Interfaces;
using PaymentService.Domain.Enum;
using System.Security.Claims;

namespace PaymentService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("admin")]
    public class AdminController : ControllerBase
    {
        private readonly IPaymentTransactionRepository _paymentTransactionRepository;
        private readonly IRefundService _refundService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IPaymentTransactionRepository paymentTransactionRepository,IRefundService refundService,ILogger<AdminController> logger)
        {
            _paymentTransactionRepository = paymentTransactionRepository;
            _refundService = refundService;
            _logger = logger;
        }
        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactions([FromQuery] PaymentStatus? status,[FromQuery] int? orderId,[FromQuery] DateTime? fromDate,[FromQuery] DateTime? toDate,[FromQuery] int page = 1,[FromQuery] int pageSize = 20)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 200 ? 20 : pageSize;
            var (items, totalCount) = await _paymentTransactionRepository.SearchAsync(status, orderId, fromDate, toDate, page, pageSize);

            return Ok(new PagedResult<PaymentService.Domain.Entities.PaymentTransaction>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        [HttpGet("transactions/{id}")]
        public async Task<IActionResult> GetTransaction(int id)
        {
            var transaction = await _paymentTransactionRepository.GetByIdAsync(id);
            if (transaction == null)
                return NotFound(Error("Transaction not found.", "TRANSACTION_NOT_FOUND"));
            return Ok(transaction);
        }
        [HttpPost("transactions/{id}/refund")]
        public async Task<IActionResult> Refund(int id, [FromBody] RefundRequest? request)
        {
            var adminUserId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            _logger.LogInformation("Admin {AdminUserId} requested refund for transaction {TransactionId}, amount={Amount}",
              adminUserId, id, request?.Amount);
            var result = await _refundService.RefundAsync(id, request?.Amount);
            if (!result.Success)
            {
                _logger.LogWarning("Refund failed for transaction {TransactionId}: {Message}", id, result.Message);
                return BadRequest(Error(result.Message, "REFUND_FAILED"));
            }
            _logger.LogInformation("Refund succeeded for transaction {TransactionId}", id);
            return Ok(new { success = true, message = result.Message });
        }
        [HttpGet("reports/summary")]
        public async Task<IActionResult> GetSummary([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var summary = await _paymentTransactionRepository.GetSummaryAsync(fromDate, toDate);
            return Ok(summary);
        }
        private ApiErrorResponse Error(string message, string errorCode) => new()
        {
            Success = false,
            Message = message,
            ErrorCode = errorCode,
            TraceId = HttpContext.TraceIdentifier
        };
    }
}
