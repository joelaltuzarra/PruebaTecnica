using MediatR;
using PruebaTecnica.Infrastructure;

namespace PruebaTecnica.Application.Handlers
{
    public class ProcessLoanCommandHandler : IRequestHandler<Commands.ProcessLoanCommand, bool>
    {
        private readonly LoanBankDB _context;

        public ProcessLoanCommandHandler(LoanBankDB context)
        {
            _context = context;
        }

        public async Task<bool> Handle(Commands.ProcessLoanCommand request, CancellationToken cancellationToken)
        {
            var loan = await _context.LoanRequests.FindAsync(new object[] { request.LoanId }, cancellationToken);

            if (loan == null) return false;

            if (request.Approve)
            {
                loan.Approve();
            }
            else
            {
                loan.Reject();
            }

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}