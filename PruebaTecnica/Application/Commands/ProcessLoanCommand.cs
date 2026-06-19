using MediatR;

namespace PruebaTecnica.Application.Commands
{
    public class ProcessLoanCommand : IRequest<bool>
    {
        public long LoanId { get; set; }
        public bool Approve { get; set; }
    }
}