using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PaymentService.Application.Common.Configurations;
using PaymentService.Application.Interfaces;
using PaymentService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PaymentService.Infrastructure.Services
{
    public class JwtTokenService : ITokenService
    {
        private readonly IOptions<JwtSettings> _settings;

        public JwtTokenService(IOptions<JwtSettings> settings)
        {
            _settings = settings;
        }
        public string GenerateToken(User user)
        {
            if (string.IsNullOrWhiteSpace(_settings.Value.Key))
                throw new InvalidOperationException("JWT signing key is not configured.");

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, user.Role)

            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Value.Key));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Value.Issuer,
                audience: _settings.Value.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_settings.Value.ExpiryMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
