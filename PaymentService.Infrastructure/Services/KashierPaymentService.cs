using Microsoft.Extensions.Options;
using PaymentService.Application.Common.Configurations;
using PaymentService.Application.DTOs.Kashier;
using PaymentService.Application.DTOs.Requests;
using PaymentService.Application.DTOs.Responses;
using PaymentService.Application.DTOs.Webhook;
using PaymentService.Application.Interfaces;
using PaymentService.Application.Interfaces.IRepository;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;


namespace PaymentService.Infrastructure.Services
{
    public class KashierPaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly IPaymentTransactionRepository _paymentTransactionRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly KashierSettings _settings;
        public KashierPaymentService(HttpClient httpClient,IOptions<KashierSettings> options,IPaymentTransactionRepository paymentTransactionRepository , IOrderRepository orderRepository)
        {
            _httpClient = httpClient;
            _paymentTransactionRepository = paymentTransactionRepository;
            _orderRepository = orderRepository;
            _settings = options.Value;

            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        }
        public async Task<CreatePaymentResponse> CreatePaymentSessionAsync(CreatePaymentRequest request,int authenticatedUserId)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Clear();
                if (string.IsNullOrWhiteSpace(_settings.SecretKey))
                    throw new Exception("SecretKey is empty");

                if (string.IsNullOrWhiteSpace(_settings.ApiKey))
                    throw new Exception("ApiKey is empty");

                if (string.IsNullOrWhiteSpace(_settings.MerchantId))
                    throw new Exception("MerchantId is empty");

                _httpClient.DefaultRequestHeaders.Add("Authorization", _settings.SecretKey);
                _httpClient.DefaultRequestHeaders.Add("api-key", _settings.ApiKey);

                var order = await _orderRepository.GetByIdAsync(request.OrderId);
                if (order == null)
                {
                    return new CreatePaymentResponse
                    {
                        Success = false,
                        Message = "Order not found."
                    };
                }
                if (order.UserId != authenticatedUserId)
                {
                    return new CreatePaymentResponse
                    {
                        Success = false,
                        Message = "Order not found."
                    };
                }
                if (order.IsPaid)
                {
                    return new CreatePaymentResponse
                    {
                        Success = false,
                        Message = "Order is already paid."
                    };
                }

                var existingTransaction =await _paymentTransactionRepository.GetPendingByOrderIdAsync(request.OrderId);
                if (existingTransaction != null)
                {
                    return new CreatePaymentResponse
                    {
                        Success = true,
                        PaymentUrl = existingTransaction.PaymentUrl,
                        SessionId = existingTransaction.SessionId,
                        Status = "PENDING",
                        Message = "Existing payment session returned."
                    };
                }
                var paymentRequest = new KashierPaymentSessionRequest
                {
                    PaymentType = "credit",
                    // Amount = request.Amount,
                    Amount = order.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                    Currency = order.Currency,
                    Order = request.OrderId.ToString(),
                    MerchantId = _settings.MerchantId,
                    MerchantRedirect = _settings.MerchantRedirect,

                    Customer = new CustomerDto
                    {
                        Email = request.CustomerEmail,
                        Reference = request.OrderId.ToString()
                    }
                };

                var response = await _httpClient.PostAsJsonAsync("v3/payment/sessions",paymentRequest);
                var responseBody = await response.Content.ReadAsStringAsync();
                
                if (!response.IsSuccessStatusCode)
                {
                    return new CreatePaymentResponse
                    {
                        Success = false,
                        Message = responseBody
                    };
                }
              
                var result = await response.Content.ReadFromJsonAsync<KashierPaymentSessionResponse>();
                var transaction = new PaymentTransaction
                {
                    OrderId = request.OrderId,
                    Amount = order.Amount,
                    Currency = order.Currency,
                    SessionId = result?.Id ?? "",
                    MerchantReference = result?.Id ?? "",
                    PaymentUrl = result?.SessionUrl ?? "",
                    PaymentStatus = PaymentStatus.Pending,
                    CustomerEmail = request.CustomerEmail,
                    CreatedDate = DateTime.Now
                };
                await _paymentTransactionRepository.AddAsync(transaction);
                await _paymentTransactionRepository.SaveChanges();
                return new CreatePaymentResponse
                {
                    Success = true,
                    PaymentUrl = result?.SessionUrl ?? "",
                    SessionId = result?.Id ?? "",
                    Status = result?.Status ?? "",
                    Message = "Payment session created successfully."
                };
            }
            catch(Exception)
            {
                throw;
            }
        }

        public Task HandleWebhookAsync(KashierWebhookRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
