using Shared.DTOs.SubscriptionDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface ISubscriptionService
    {
        Task<IEnumerable<SubscriptionDto>> GetAllAsync();
        Task<SubscriptionDetailsDto?> GetByIdAsync(int id);
        Task<IEnumerable<SubscriptionDto>> GetByUserIdAsync(int userId);
        Task<IEnumerable<SubscriptionDto>> GetActiveSubscriptionsAsync();
        Task AddAsync(CreateSubscriptionDto dto);
        Task UpdateAsync(UpdateSubscriptionDto dto, int id);
        Task<bool> DeleteAsync(int id);
    }
}
