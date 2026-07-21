using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PaymentService.Application.DTOs.Kashier
{
    public class KashierPaymentSessionResponse
    {
            [JsonPropertyName("sessionUrl")]
            public string SessionUrl { get; set; } = string.Empty;

            [JsonPropertyName("status")]
            public string Status { get; set; } = string.Empty;

            [JsonPropertyName("_id")]
            public string Id { get; set; } = string.Empty;
        
    }
}
