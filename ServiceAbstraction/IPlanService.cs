using Shared.DTOs.PlanDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanDto>> GetAllAsync();
        Task<PlanDetailsDto?> GetByIdAsync(int id);
        Task AddAsync(CreatePlanDto createPlanDto);
        Task UpdateAsync(UpdatePlanDto  updatePlanDto, int id);
        Task<bool> DeleteAsync(int id);
    }
}
