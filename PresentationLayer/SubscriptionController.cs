using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DTOs.SubscriptionDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionsController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSubscriptionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            await _subscriptionService.AddAsync(dto);
            return Ok(new { message = "Subscription created successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var subs = await _subscriptionService.GetAllAsync();
            return Ok(subs);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var subs = await _subscriptionService.GetActiveSubscriptionsAsync();
            return Ok(subs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sub = await _subscriptionService.GetByIdAsync(id);
            if (sub == null)
                return NotFound($"Subscription with ID {id} not found.");
            return Ok(sub);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var subs = await _subscriptionService.GetByUserIdAsync(userId);
            return Ok(subs);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSubscriptionDto dto)
        {
            try
            {
                await _subscriptionService.UpdateAsync(dto, id);
                return Ok(new { message = "Subscription updated successfully." });
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _subscriptionService.DeleteAsync(id);
            if (deleted)
                return Ok("Deleted successfully.");
            return NotFound("Subscription not found.");
        }
    }
}
