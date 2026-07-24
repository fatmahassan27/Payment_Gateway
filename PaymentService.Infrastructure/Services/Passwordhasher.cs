using BCrypt.Net;
using PaymentService.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace PaymentService.Infrastructure.Services
{
    public class Passwordhasher : IPasswordhasher
    {
        private const int WorkFactor = 12;

        public string Hash(string password)
        {
            return  BCrypt.Net.BCrypt.HashPassword(password, workFactor: WorkFactor);
        }

        public bool Verify(string password, string storedHash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, storedHash);
            }
            catch (SaltParseException)
            {
                return false;
            }
        }
    }
}
