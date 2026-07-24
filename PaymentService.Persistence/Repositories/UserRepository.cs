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
    public class UserRepository : IUserRepository
    {
        private readonly PaymentDbContext _dbContext;

        public UserRepository(PaymentDbContext dbContext) 
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(User user)
        {
            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
        }

        public  async Task<User?> GetByEmailAsync(string email)
        {
            var normalized = email.Trim().ToLowerInvariant();
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == normalized);
        }
    }
}
