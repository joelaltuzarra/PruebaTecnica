using MediatR;
using PruebaTecnica.Domain.Factories;
using PruebaTecnica.Infrastructure;

namespace PruebaTecnica.Application.Handlers
{
    public class RequestLoanCommandHandler : IRequestHandler<Commands.RequestLoanCommand, long>
    {
        private readonly LoanBankDB _context;

        public RequestLoanCommandHandler(LoanBankDB context)
        {
            _context = context;
        }

        public async Task<long> Handle(Commands.RequestLoanCommand request, CancellationToken cancellationToken)
        {
            var loanRequest = LoanRequestFactory.CreateLoanRequest(request.UserId, request.Amount, request.TermInMonths);

            _context.LoanRequests.Add(loanRequest);
            await _context.SaveChangesAsync(cancellationToken);

            return loanRequest.Id;
        }
    }
}