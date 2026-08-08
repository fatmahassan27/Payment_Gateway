using PaymentService.Application.DTOs;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enum;

namespace PaymentService.Application.Interfaces
{
    public interface IPaymentTransactionRepository
    {
        Task AddAsync(PaymentTransaction transaction);

        Task<PaymentTransaction> GetByOrderIdAsync(int orderId);
        Task<PaymentTransaction> GetByIdAsync(int id);

        Task UpdateAsync(PaymentTransaction transaction);
        Task SaveChanges();
        Task<PaymentTransaction?> GetPendingByOrderIdAsync(int orderId);
        Task<int> TryApplyWebhookUpdateAsync(int orderId,string newTransactionId,PaymentStatus status,string kashierOrderId,string paymentMethod);
        Task<(List<PaymentTransaction> Items, int TotalCount)> SearchAsync(
           PaymentStatus? status, int? orderId, DateTime? fromDate, DateTime? toDate, int page, int pageSize);
        Task<PaymentSummary> GetSummaryAsync(DateTime? fromDate, DateTime? toDate);
        Task MarkAsRefundedAsync(int transactionId);

    }
}
