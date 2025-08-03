using Domain.Contract;
using Domain.Models;
using ServiceAbstraction;
using Shared.DTOs.PaymentDtos;

namespace ServiceImplementation
{
    public class PaymentServices : IPaymentServices
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentServices(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }
        public async Task AddAsync(CreatePaymentDto dto)
        {
            var payment = new Payment
            {
                UserId = dto.UserId,
                Amount = dto.Amount,
                TransactionId = dto.TransactionId,
                SubscriptionId = dto.SubscriptionId,
                Status = (Domain.Enums.Status)dto.Status,
            };
            await _paymentRepository.AddASync(payment);
            await _paymentRepository.SaveAsync();
        }

        public async Task<PaymentDetailsDto?> GetByTransactionIdAsync(string transactionId)
        {
            var payment = await _paymentRepository.GetByTransactionIdAsync(transactionId);
            if (payment == null)
                return null;

            return new PaymentDetailsDto
            {
                Id = payment.Id,
                UserId = payment.UserId,
                Amount = payment.Amount,
                Status =(Shared.Enums.Status) payment.Status,
                TransactionId = payment.TransactionId,
                SubscriptionId = payment.SubscriptionId
            };
        }

        public async Task<IEnumerable<PaymentDto>> GetByUserIdAsync(int userId)
        {
            var payments = await _paymentRepository.GetByUserIdAsync(userId);
            if (payments is null)
                return [];

            return payments.Select(p => new PaymentDto
            {
                Id = p.Id,
                Amount = p.Amount,
                Status = (Shared.Enums.Status)p.Status,
                TransactionId = p.TransactionId
            });
        }

        public async Task<IEnumerable<PaymentDto>> GetAllAsync()
        {
            var payments = await _paymentRepository.GetAllAsync();
            if(payments is null)
                return [];
            return payments.Select(p => new PaymentDto
            {
                Id = p.Id,
                Amount = p.Amount,
                Status =(Shared.Enums.Status) p.Status,
                TransactionId = p.TransactionId
            });
        }
        public async Task<PaymentDto?> GetByIdAsync(int id)
        {
            var p = await _paymentRepository.GetByIdAsync(id);
            if (p == null) throw new Exception("Payment With  {id} Not Found ");

            return new PaymentDto
            {
                Id = p.Id,
                Amount = p.Amount,
                Status = (Shared.Enums.Status)p.Status,
                TransactionId = p.TransactionId
            };
        }
    }

}
