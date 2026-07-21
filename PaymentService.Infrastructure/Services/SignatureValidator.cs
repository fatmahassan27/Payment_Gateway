using PaymentService.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PaymentService.Infrastructure.Services
{
    public class SignatureValidator : ISignatureValidator
    {
        public bool ValidateSignature(string requestBody,string receivedSignature ,string secretKey)
        {
            using JsonDocument document = JsonDocument.Parse(requestBody);
            var data = document.RootElement.GetProperty("data");
            var signatureKeys = data.GetProperty("signatureKeys");
            var builder = new StringBuilder();
            foreach(var key in signatureKeys.EnumerateArray())
            {
                string propertyName = key.GetString()!;
                if(data.TryGetProperty(propertyName,out var value))
                {
                    // builder.Append($"{propertyName}={value}&");
                    builder.Append($"{propertyName}={value.ToString()}&");
                }
            }
            if(builder.Length>0)
                builder.Length--;
            Console.WriteLine($"[DEBUG] String to sign: {builder}");

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(builder.ToString()));
            var computedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();
            //  return computedSignature == receivedSignature.ToLower();
            // TEMP DEBUG - remove after fixing the mismatch
            Console.WriteLine($"[DEBUG] Computed signature: {computedSignature}");
            Console.WriteLine($"[DEBUG] Received signature: {receivedSignature}");

            return string.Equals(computedSignature,receivedSignature,StringComparison.OrdinalIgnoreCase);

        }
    }
}
