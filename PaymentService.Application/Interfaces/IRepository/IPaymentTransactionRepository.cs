using PaymentService.Domain.Entities;
using PaymentService.Domain.Enum;

namespace PaymentService.Application.Interfaces
{
    public interface IPaymentTransactionRepository
    {
        Task AddAsync(PaymentTransaction transaction);

        Task<PaymentTransaction?> GetByOrderIdAsync(int orderId);

        Task UpdateAsync(PaymentTransaction transaction);
        Task SaveChanges();
        Task<PaymentTransaction?> GetPendingByOrderIdAsync(int orderId);
        Task<int> TryApplyWebhookUpdateAsync(int orderId,string newTransactionId,PaymentStatus status,string kashierOrderId,string paymentMethod);
    }
}
