using Microsoft.EntityFrameworkCore;
using PaymentService.Application.Interfaces.IRepository;
using PaymentService.Domain.Entities;
using PaymentService.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Persistence.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly PaymentDbContext _context;

        public OrderRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> GetByIdAsync(int orderId)
        {
            return await _context.Orders.FirstOrDefaultAsync(x => x.Id == orderId);
        }
    }
}
