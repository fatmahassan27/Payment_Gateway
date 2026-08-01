using Microsoft.EntityFrameworkCore;
using PaymentService.Application.Interfaces;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Enum;
using PaymentService.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Persistence.Repositories
{
    public class PaymentTransactionRepository : IPaymentTransactionRepository
    {
        private readonly PaymentDbContext _context;

        public PaymentTransactionRepository(PaymentDbContext context) 
        {
            _context = context;
        }

        public async Task AddAsync(PaymentTransaction transaction)
        {
            _context.PaymentTransactions.Add(transaction);
            await _context.SaveChangesAsync();
        }

        public  async Task<PaymentTransaction?> GetByOrderIdAsync(int orderId)
        {
            return await _context.PaymentTransactions.FirstOrDefaultAsync(x => x.OrderId == orderId);
        }

        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PaymentTransaction transaction)
        {
            _context.PaymentTransactions.Update(transaction);
            await _context.SaveChangesAsync();
        }
        public async Task<PaymentTransaction?> GetPendingByOrderIdAsync(int orderId)
        {
            return await _context.PaymentTransactions.FirstOrDefaultAsync(x =>x.OrderId == orderId &&x.PaymentStatus == PaymentStatus.Pending);
        }

        public async Task<int> TryApplyWebhookUpdateAsync(int orderId, string newTransactionId, PaymentStatus status, string kashierOrderId, string paymentMethod)
        {
            await using var dbTransaction = await _context.Database.BeginTransactionAsync();
            var rowsAffected = await _context.PaymentTransactions
                .Where(x => x.OrderId == orderId &&
                            (x.TransactionId == null || x.TransactionId != newTransactionId))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.PaymentStatus, status)
                    .SetProperty(x => x.TransactionId, newTransactionId)
                    .SetProperty(x => x.KashierOrderId, kashierOrderId)
                    .SetProperty(x => x.PaymentMethod, paymentMethod)
                    .SetProperty(x => x.UpdatedDate, DateTime.UtcNow));

            if (rowsAffected > 0 && status == PaymentStatus.Paid)
            {
                await _context.Orders
                    .Where(o => o.Id == orderId)
                    .ExecuteUpdateAsync(setters => setters.SetProperty(o => o.IsPaid, true));
            }

            await dbTransaction.CommitAsync();
            return rowsAffected;
        }
    }
}
