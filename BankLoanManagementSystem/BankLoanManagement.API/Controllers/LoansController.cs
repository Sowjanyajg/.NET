using BankLoanManagement.API.DTOs;
using BankLoanManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankLoanManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _service;

        public LoansController(ILoanService service)
        {
            _service = service;
        }

        // GET api/loans
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var loans = await _service.GetAllLoansAsync();
            return Ok(loans);
        }

        // GET api/loans/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var loan = await _service.GetLoanByIdAsync(id);
            if (loan == null)
                return NotFound($"Loan {id} not found.");
            return Ok(loan);
        }

        // POST api/loans/apply
        [HttpPost("apply")]
        public async Task<IActionResult> Apply(LoanApplicationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _service.ApplyLoanAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.ApplicationId }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/loans/approve/1
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _service.ApproveLoanAsync(id);
            if (result == null)
                return NotFound($"Loan {id} not found.");
            return Ok(result);
        }

        // PUT api/loans/reject/1
        [HttpPut("reject/{id}")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _service.RejectLoanAsync(id);
            if (result == null)
                return NotFound($"Loan {id} not found.");
            return Ok(result);
        }

        // GET api/loans/emi?principal=500000&rate=10&months=60
        [HttpGet("emi")]
        public IActionResult CalculateEMI(
            decimal principal,
            decimal rate,
            int     months)
        {
            if (principal <= 0 || rate <= 0 || months <= 0)
                return BadRequest("All values must be greater than 0.");

            double emi = _service.CalculateEMI(principal, rate, months);

            return Ok(new
            {
                Principal    = principal,
                InterestRate = rate,
                Months       = months,
                MonthlyEMI   = emi,
                TotalPayment = Math.Round(emi * months, 2),
                TotalInterest = Math.Round((emi * months) - (double)principal, 2)
            });
        }
    }
}