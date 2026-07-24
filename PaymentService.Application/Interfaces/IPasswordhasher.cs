using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentService.Application.Interfaces
{
    public interface IPasswordhasher
    {
        string Hash(string password);
        bool Verify(string password, string storedHash);
    }
}
