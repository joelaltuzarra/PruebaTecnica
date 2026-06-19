using MediatR;

namespace PruebaTecnica.Application.Loan
{
    public class ApplyForLoanCommand : IRequest
    {
        public decimal Amount { get; private set; }

        public int TermInMonths { get; private set; }
    }
}