using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PaymentService.Application.DTOs.Authentication;
using PaymentService.Application.Interfaces;
using PaymentService.Application.Interfaces.IRepository;
using PaymentService.Domain.Entities;


namespace PaymentService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("auth")]

    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequestDTO request)
        {
            var response = await _authenticationService.Register(request);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);

        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            var response = await _authenticationService.Login(request);

            if (!response.Success)
                return Unauthorized(response);

            return Ok(response);

        }
        [HttpPost("Refresh")]
        public async Task<IActionResult> Refresh(RefreshRequestDTO request)
        {
            var response = await _authenticationService.Refresh(request);

            if (!response.Success)
                return Unauthorized(response);

            return Ok(response);
        }
    }
}
