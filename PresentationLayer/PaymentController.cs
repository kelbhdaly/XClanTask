using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DTOs.PaymentDtos;

namespace PresentationLayer
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController :ControllerBase
    {
        private readonly IPaymentServices _paymentServices;

        public PaymentController(IPaymentServices paymentServices)
        {
            _paymentServices = paymentServices;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePaymentDto paymentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            await _paymentServices.AddAsync(paymentDto);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _paymentServices.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _paymentServices.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }
    }
}
