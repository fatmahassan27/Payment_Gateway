using Microsoft.Extensions.Options;
using PaymentService.Application.Common.Configurations;
using PaymentService.Application.DTOs.Responses;
using PaymentService.Application.Interfaces;
using PaymentService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Infrastructure.Services
{
    public class RefundService : IRefundService
    {
        private readonly HttpClient _httpClient;
        private readonly IPaymentTransactionRepository _transactionRepository;
        private readonly KashierSettings _settings;

        public RefundService(HttpClient httpClient,IOptions<KashierSettings> options,IPaymentTransactionRepository transactionRepository)
        {
            _httpClient = httpClient;
            _transactionRepository = transactionRepository;
            _settings = options.Value;
            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        }

        public async Task<RefundResult> RefundAsync(int transactionId, decimal? amount)
        {
            var transaction = await _transactionRepository.GetByIdAsync(transactionId);
            if(transaction ==null)
                return new RefundResult { Success = false, Message = "Transaction not found." };

            if (transaction.PaymentStatus != PaymentStatus.Paid)
                return new RefundResult { Success = false, Message = "Only paid transactions can be refunded." };
            if (string.IsNullOrWhiteSpace(transaction.KashierOrderId) || string.IsNullOrWhiteSpace(transaction.TransactionId))
                return new RefundResult { Success = false, Message = "Transaction is missing the Kashier identifiers required for a refund." };
            if (amount.HasValue && amount.Value > transaction.Amount)
                return new RefundResult { Success = false, Message = "Refund amount cannot exceed the original payment amount." };

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", _settings.SecretKey);
            _httpClient.DefaultRequestHeaders.Add("api-key", _settings.ApiKey);

            var refundUrl = $"v3/orders/{transaction.KashierOrderId}/{transaction.TransactionId}/refund";

            var httpRequest = new HttpRequestMessage(HttpMethod.Put, refundUrl);
            if (amount.HasValue)
            {
                httpRequest.Content = JsonContent.Create(new
                {
                    amount = amount.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
                });
            }

            var response = await _httpClient.SendAsync(httpRequest);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return new RefundResult { Success = false, Message = responseBody };

            await _transactionRepository.MarkAsRefundedAsync(transaction.Id);

            return new RefundResult { Success = true, Message = "Refund processed successfully." };

        }
    }
}
