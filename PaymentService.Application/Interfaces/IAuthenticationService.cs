using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.DTOs.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<AuthResponseDTO> Register(RegisterRequestDTO request);
        Task<AuthResponseDTO> Login(LoginRequestDTO request);
        Task<AuthResponseDTO> Refresh(RefreshRequestDTO request);


    }
}
