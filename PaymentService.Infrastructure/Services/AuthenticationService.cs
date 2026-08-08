using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.DTOs.Authentication;
using PaymentService.Application.Interfaces;
using PaymentService.Application.Interfaces.IRepository;
using PaymentService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Infrastructure.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordhasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private const int RefreshTokenValidDays = 30;
        private const int AccessTokenValidMinutes = 60;

        public AuthenticationService(IUserRepository userRepository, IPasswordhasher passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDTO> Register(RegisterRequestDTO request)
        {
            var existing = await _userRepository.GetByEmailAsync(request.Email);
            if (existing != null)
            {
                return new AuthResponseDTO
                {
                    Success = false,
                    Message = "Unable to register with this email address."
                };
            }
            var user = new User
            {
                Email = request.Email.Trim().ToLowerInvariant(),
                PasswordHash = _passwordHasher.Hash(request.Password),
                FullName = request.FullName,
                CreatedDate = DateTime.Now,
                Role = "Customer",
                RefreshToken = GenerateRefreshToken(),
                RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(RefreshTokenValidDays),
            };

            await _userRepository.AddAsync(user);

            var token = _tokenService.GenerateToken(user);

            return new AuthResponseDTO
            {
                Success = true,
                Message = "Registered successfully.",
                Token = token,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(AccessTokenValidMinutes),
                RefreshToken = user.RefreshToken,
            };

        }
        public async Task<AuthResponseDTO> Login(LoginRequestDTO request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                return new AuthResponseDTO
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            user.RefreshToken = GenerateRefreshToken();
            user.RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(RefreshTokenValidDays);
            await _userRepository.UpdateAsync(user);

            var token = _tokenService.GenerateToken(user);
            return new AuthResponseDTO
            {
                Success = true,
                Message = "Login successful.",
                Token = token,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(AccessTokenValidMinutes),
                RefreshToken = user.RefreshToken,

            };
        }

        public  async Task<AuthResponseDTO> Refresh(RefreshRequestDTO request)
        {
            var user = await _userRepository.GetByRefreshTokenAsync(request.RefreshToken);
            if (user == null || user.RefreshTokenExpiresAtUtc == null || user.RefreshTokenExpiresAtUtc < DateTime.UtcNow)
            {
                return new AuthResponseDTO
                {
                    Success = false,
                    Message = "Invalid or expired refresh token."
                };
            }
            user.RefreshToken = GenerateRefreshToken();
            user.RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(RefreshTokenValidDays);
            await _userRepository.UpdateAsync(user);
            var token = _tokenService.GenerateToken(user);
            return new AuthResponseDTO
            {
                Success = true,
                Message = "Token refreshed.",
                Token = token,
                RefreshToken = user.RefreshToken,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(AccessTokenValidMinutes)
            };

        }
        private static string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}
