using PaymentService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.Interfaces.IRepository
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int orderId);
    }
}
