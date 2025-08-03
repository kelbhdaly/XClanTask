using Shared.DTOs.PaymentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IPaymentServices
    {
        Task AddAsync(CreatePaymentDto dto);
        Task<IEnumerable<PaymentDto>> GetByUserIdAsync(int userId);
        Task<PaymentDetailsDto?> GetByTransactionIdAsync(string transactionId);
        Task<IEnumerable<PaymentDto>> GetAllAsync();
        Task<PaymentDto?> GetByIdAsync(int id);

    }
}
