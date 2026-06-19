using MediatR;

namespace PruebaTecnica.Application.Commands
{
    public class RequestLoanCommand : IRequest<long>
    {
        public long UserId { get; set; }
        public decimal Amount { get; set; }
        public int TermInMonths { get; set; }
    }
}