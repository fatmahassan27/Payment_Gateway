using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentService.Application.Common.Configurations;
using PaymentService.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Infrastructure.Services
{
    public class SmtpEmailService :IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(IOptions<EmailSettings> options, ILogger<SmtpEmailService> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        public async Task SendPaymentConfirmationAsync(string toEmail, int orderId, decimal amount, string currency)
        {
            if (string.IsNullOrWhiteSpace(toEmail) || string.IsNullOrWhiteSpace(_settings.SmtpHost))
            {
                _logger.LogWarning("Skipping payment confirmation email for order {OrderId}: missing recipient or SMTP config.", orderId);
                return;
            }
            try
            {
                using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
                {
                    Credentials = new NetworkCredential(_settings.SmtpUser, _settings.SmtpPassword),
                    EnableSsl = _settings.EnableSsl
                };

                using var message = new MailMessage
                {
                    From = new MailAddress(_settings.FromAddress, _settings.FromName),
                    Subject = $"Payment confirmation - Order #{orderId}",
                    Body = $"Your payment of {amount:0.00} {currency} for order #{orderId} was received successfully.",
                    IsBodyHtml = false
                };
                message.To.Add(toEmail);

                await client.SendMailAsync(message);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send payment confirmation email for order {OrderId}.", orderId);
            }
        }
    }
}
