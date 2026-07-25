using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PaymentService.Application.DTOs.Requests;
using PaymentService.Application.Interfaces;
using System.Runtime;
using System.Security.Claims;

namespace PaymentService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [EnableRateLimiting("payment-create")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }
        [HttpPost("CreatePaymentSession")]

        public async Task<IActionResult> CreatePaymentSession(CreatePaymentRequest request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                              ?? User.FindFirstValue("sub");

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized("Invalid or missing user identity in token.");

            var result = await _paymentService.CreatePaymentSessionAsync(request , userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
