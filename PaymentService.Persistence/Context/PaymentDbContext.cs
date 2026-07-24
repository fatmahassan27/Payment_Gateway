using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Persistence.Context
{
    public class PaymentDbContext :DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
        {
        }
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<PaymentTransaction>()
                .HasIndex(x => x.TransactionId)
                .IsUnique()
                .HasFilter("[TransactionId] IS NOT NULL AND [TransactionId] <> ''")
                .HasDatabaseName("IX_PaymentTransactions_TransactionId_Unique");

            modelBuilder.Entity<User>()
               .HasIndex(x => x.Email)
               .IsUnique()
               .HasDatabaseName("IX_Users_Email_Unique");

            modelBuilder.Entity<User>()
                .Property(x => x.Email)
                .HasMaxLength(256);
        }

    }
}
