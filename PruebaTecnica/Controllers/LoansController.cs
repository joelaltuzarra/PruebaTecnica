using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Commands;
using PruebaTecnica.Application.Queries;

namespace PruebaTecnica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoansController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LoansController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> RequestLoan([FromBody] RequestLoanCommand command)
        {
            var loanId = await _mediator.Send(command);
            return Ok(new { LoanId = loanId, Message = "Loan requested successfully." });
        }

        [HttpPost("{id}/process")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProcessLoan(long id, [FromBody] bool approve)
        {
            var success = await _mediator.Send(new ProcessLoanCommand { LoanId = id, Approve = approve });
            if (!success) return NotFound(new { message = "Loan not found" });

            var status = approve ? "approved" : "rejected";
            return Ok(new { message = $"Loan {status} successfully." });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserLoans(long userId)
        {
            var loans = await _mediator.Send(new GetUserLoansQuery { UserId = userId });
            return Ok(loans);
        }
    }
}