using Domain.Contract;
using Domain.Models;
using ServiceAbstraction;
using Shared.DTOs.PlanDto;

namespace ServiceImplementation
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan> _repository;

        public PlanService(IGenericRepository<Plan> repository)
        {
            _repository = repository;
        }

        public async Task AddAsync(CreatePlanDto createPlanDto)
        { 
            var plan = new Plan
            {
                
                Name = createPlanDto.Name,
                Price = createPlanDto.Price,
                DurationInDays = createPlanDto.DurationInDays
            };
            await _repository.AddASync(plan);
            await _repository.SaveAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var plan = await _repository.GetByIdAsync(id);

            if (plan == null)
                return false;

            _repository.Delete(plan);
            await _repository.SaveAsync();
            return true;
        }

        public async Task<IEnumerable<PlanDto>> GetAllAsync()
        {
            var plans = await _repository.GetAllAsync();
            return plans.Select(p => new PlanDto
            {
                Name = p.Name,
                Price = p.Price,
                DurationInDays = p.DurationInDays
            });
        }

        public async Task<PlanDetailsDto?> GetByIdAsync(int id)
        {
            var plan = await _repository.GetByIdAsync(id);

            if (plan is null)
                throw new Exception($"Can Not Found Plan With This {id}");
            return new PlanDetailsDto
            {
                Name = plan.Name,
                Price = plan.Price,
            };

        }

        public async Task UpdateAsync(UpdatePlanDto updatePlanDto, int id)
        {
            var findPlan = await _repository.GetByIdAsync(id);
            if (findPlan == null) throw new Exception($"Can Not Found Plan With This {id}");
            findPlan.Name = updatePlanDto.Name;
            findPlan.Price = updatePlanDto.Price;
            findPlan.DurationInDays = updatePlanDto.DurationInDays;
            _repository.Update(findPlan);
            await _repository.SaveAsync();
        }
   
    }
}
