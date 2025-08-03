using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contract
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
       
        Task<IEnumerable<Payment>> GetByUserIdAsync(int userId);
        Task<Payment?> GetByTransactionIdAsync(string transactionId);
    }
}
