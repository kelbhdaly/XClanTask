using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DTOs.PlanDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlansController : ControllerBase
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _planService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PlanDetailsDto>> GetById(int id)
        {
            var result = await _planService.GetByIdAsync(id);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePlanDto createPlanDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            await _planService.AddAsync(createPlanDto);
            return Ok(createPlanDto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePlanDto updatePlanDto)
        {
            try
            {
                await _planService.UpdateAsync(updatePlanDto, id);
                return Ok(new { message = "Plan updated successfully." });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var IsDeleted = await  _planService.DeleteAsync(id);
            if (IsDeleted)
                return Ok("Deleted Success");
            return Ok("Planning Is Not Deleted");

        }
    }
}
