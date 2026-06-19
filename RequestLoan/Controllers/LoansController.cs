using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Commands;
using PruebaTecnica.Application.Queries;
using System.Security.Claims;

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
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!long.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Token inválido" });
            }

            // Always bind the loan request to the authenticated user.
            command.UserId = userId;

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

        [HttpGet]
        public async Task<IActionResult> GetLoans()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(roleClaim))
            {
                return Unauthorized(new { message = "Token inválido" });
            }

            if (roleClaim == "Admin")
            {
                var loans = await _mediator.Send(new GetAllLoansQuery());
                return Ok(loans);
            }
            else
            {
                if (!long.TryParse(userIdClaim, out var userId))
                {
                    return Unauthorized(new { message = "Token inválido" });
                }

                var loans = await _mediator.Send(new GetUserLoansQuery { UserId = userId });
                return Ok(loans);
            }
        }
    }
}