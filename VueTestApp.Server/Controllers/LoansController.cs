using Microsoft.AspNetCore.Mvc;
using VueTestApp.Server.Models;

namespace VueTestApp.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController(ILogger<LoansController> logger, PgDbContext db) : ControllerBase
    {
        private readonly ILogger<LoansController> _logger = logger;
        private readonly PgDbContext _db = db;

        [HttpGet]
        [ProducesResponseType<IEnumerable<Loan>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            return Ok(_db.Loans);
        }

        [HttpGet("filter")]
        [ProducesResponseType<IEnumerable<Loan>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFiltered([FromQuery] LoanStatus[]? status = null, decimal? minAmount = null, decimal? maxAmount = null, int? minTerm = null, int? maxTerm = null)
        {
            var loans = _db.Loans.Where(b =>
                (status == null || status.Contains(b.Status)) &&
                (!minAmount.HasValue || b.Amount >= minAmount.Value) &&
                (!maxAmount.HasValue || b.Amount <= maxAmount.Value) &&
                (!minTerm.HasValue || b.TermValue >= minTerm.Value) &&
                (!maxTerm.HasValue || b.TermValue <= maxTerm.Value)
            );

            return Ok(loans);
        }

        [HttpPost]
        [ProducesResponseType<Loan>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLoan([FromBody] CreateLoanRequest loanRequest)
        {
            var result = _db.Loans.Add(new Loan
            {
#if NET90_OR_GREATER
                Number = Guid.CreateVersion7().ToString(),
#else
                Number = Guid.NewGuid().ToString(),
#endif
                Status = LoanStatus.Published,
                Amount = loanRequest.Amount,
                TermValue = loanRequest.TermValue,
                InterestValue = loanRequest.InterestValue,
                CreatedAt = DateTimeOffset.Now,
                ModifiedAt = DateTimeOffset.Now,
            });
            await _db.SaveChangesAsync();

            return Ok(result.Entity);
        }

        [HttpPatch("{number}")]
        [ProducesResponseType<Loan>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SetStatus(string number, LoanStatus status)
        {
            var loan = _db.Loans.FirstOrDefault(x => x.Number == number);

            if (loan is null)
            {
                return NotFound();
            }

            loan.Status = status;
            loan.ModifiedAt = DateTimeOffset.Now;
            var result = _db.Loans.Update(loan);
            await _db.SaveChangesAsync();

            return Ok(result.Entity);
        }
    }
}
