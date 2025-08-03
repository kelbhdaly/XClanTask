using Domain.Contract;
using Domain.Models;
using ServiceAbstraction;
using Shared.DTOs.SubscriptionDtos;

namespace ServiceImplementation
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly ISubscriptionRepository _repository;

        public SubscriptionService(ISubscriptionRepository repository)
        {
            _repository = repository;
        }
        public async Task AddAsync(CreateSubscriptionDto createSubscriptionDto)
        {

            var startDate = DateTime.Now;
            var endDate = startDate.AddDays(30);
            var subscription = new Subscription()
            {
                UserId = createSubscriptionDto.UserId,
                PlanId = createSubscriptionDto.PlanId,
                StartDate = startDate,
                EndDate = endDate
            };
            await _repository.AddASync(subscription);
            await _repository.SaveAsync();

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var Sub = await _repository.GetByIdAsync(id);
            if (Sub == null)
                return false;
            _repository.Delete(Sub);
            await _repository.SaveAsync();
            return true;

        }
        public async Task<IEnumerable<SubscriptionDto>> GetActiveSubscriptionsAsync()
        {
            var subs = await _repository.GetActiveSubscriptionsAsync();

            return subs.Select(s => new SubscriptionDto
            {
                Id = s.Id,
                PlanName = s.Plan?.Name ?? "kk",
                StartDate = s.StartDate,
                EndDate = s.EndDate
            });
        }


        public async Task<IEnumerable<SubscriptionDto>> GetAllAsync()
        {
            var Result = await _repository.GetAllAsync();
            return Result.Select(s => new SubscriptionDto
            {
                Id = s.Id,
                PlanName = s.Plan?.Name ?? "NotFound",
                StartDate = s.StartDate,
                EndDate = s.EndDate
            });

        }

        public async Task<SubscriptionDetailsDto?> GetByIdAsync(int id)
        {
            var Sub = await _repository.GetByIdAsync(id);
            if (Sub == null)
                return null;
            else
            {
                return new SubscriptionDetailsDto()
                {
                    Id = Sub.Id,
                    PlanName = Sub.Plan?.Name ?? "NotFound",
                    StartDate = Sub.StartDate,
                    EndDate = Sub.EndDate
                };
            }
        }

        public async Task<IEnumerable<SubscriptionDto>> GetByUserIdAsync(int userId)
        {
            var Subs = await _repository.GetByUserIdAsync(userId);
            if (Subs == null)
                return [];

            return Subs.Select(s => new SubscriptionDto
            {
                Id = s.Id,
                PlanName = s.Plan?.Name ?? "kk",
                StartDate = s.StartDate,
                EndDate = s.EndDate
            });


        }

        public async Task UpdateAsync(UpdateSubscriptionDto updateSubscriptionDto, int id)
        {
            var sub = await _repository.GetByIdAsync(id);
            if (sub == null)
                throw new Exception($"Subscription with ID {id} not found");

            sub.UserId = updateSubscriptionDto.UserId;
            sub.PlanId = updateSubscriptionDto.PlanId;
            sub.StartDate = updateSubscriptionDto.StartDate;
            sub.EndDate = updateSubscriptionDto.EndDate;

            _repository.Update(sub);
            await _repository.SaveAsync();
        }
    }
}
