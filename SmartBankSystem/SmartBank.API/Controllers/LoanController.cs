using SmartBank.API.Models;
using SmartBank.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace SmartBank.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _service;

        public LoanController(ILoanService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var loans = await _service.GetAllLoansAsync();
            return Ok(loans);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loan = await _service.GetLoanByIdAsync(id);
            if (loan == null)
                return NotFound($"Loan {id} not found.");
            return Ok(loan);
        }

        [HttpPost]
        public async Task<IActionResult> Apply(Loan loan)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.ApplyLoanAsync(loan);
                return CreatedAtAction(nameof(GetById), new { id = result.LoanId }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("emi")]
        public IActionResult CalculateEMI(decimal principal, decimal rate, int months)
        {
            if (principal <= 0 || rate <= 0 || months <= 0)
                return BadRequest("All values must be greater than 0.");

            double emi = _service.CalculateEMI(principal, rate, months);
            return Ok(new { Principal = principal, Rate = rate, Months = months, EMI = emi });
        }
    }
}