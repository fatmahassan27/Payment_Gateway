using Microsoft.EntityFrameworkCore;
using PaymentService.Application.DTOs;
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

        public  async Task<PaymentTransaction> GetByOrderIdAsync(int orderId)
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

        public async Task<PaymentTransaction> GetByIdAsync(int id)
        {
            return await _context.PaymentTransactions.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<(List<PaymentTransaction> Items, int TotalCount)> SearchAsync(PaymentStatus? status, int? orderId, DateTime? fromDate, DateTime? toDate, int page, int pageSize)
        {
            var query = _context.PaymentTransactions.AsQueryable();

            if (status.HasValue)
                query = query.Where(x => x.PaymentStatus == status.Value);
            if (orderId.HasValue)
                query = query.Where(x => x.OrderId == orderId.Value);
            if (fromDate.HasValue)
                query = query.Where(x => x.CreatedDate >= fromDate.Value);
            if (toDate.HasValue)
                query = query.Where(x => x.CreatedDate <= toDate.Value);

            var totalCount = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.CreatedDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }

        public async Task<PaymentSummary> GetSummaryAsync(DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.PaymentTransactions.AsQueryable();
            if (fromDate.HasValue) query = query.Where(x => x.CreatedDate >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(x => x.CreatedDate <= toDate.Value);

            var grouped = await query.GroupBy(x => x.PaymentStatus).Select(g => new { Status = g.Key, Count = g.Count(), Sum = g.Sum(x => x.Amount) }).ToListAsync();

            var summary = new PaymentSummary();
            foreach (var g in grouped)
            {
                switch (g.Status)
                {
                    case PaymentStatus.Paid:
                        summary.PaidCount = g.Count;
                        summary.TotalRevenue = g.Sum;
                        break;
                    case PaymentStatus.Failed:
                        summary.FailedCount = g.Count;
                        break;
                    case PaymentStatus.Pending:
                        summary.PendingCount = g.Count;
                        break;
                    case PaymentStatus.Refunded:
                        summary.RefundedCount = g.Count;
                        break;
                    case PaymentStatus.Cancelled:
                        summary.CancelledCount = g.Count;
                        break;
                }
            }
            return summary;
        }

        public  async Task MarkAsRefundedAsync(int transactionId)
        {
            await _context.PaymentTransactions.Where(x => x.Id == transactionId).ExecuteUpdateAsync(setters => setters.SetProperty(x => x.PaymentStatus, PaymentStatus.Refunded).SetProperty(x => x.UpdatedDate, DateTime.UtcNow));
        }
    }
}
