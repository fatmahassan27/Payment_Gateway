using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Authentication
{
    public class RefreshRequestDTO
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
