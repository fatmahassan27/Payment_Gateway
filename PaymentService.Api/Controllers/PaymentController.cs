using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PaymentService.Application.DTOs.Requests;
using PaymentService.Application.Interfaces;
using System.Runtime;

namespace PaymentService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [ApiKeyAuth]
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
            
            var result = await _paymentService.CreatePaymentSessionAsync(request);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
