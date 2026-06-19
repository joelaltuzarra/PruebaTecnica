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
            // TODO - puede ser necesario aplicar un patron Saga si es que para solicitar prestamos se requiere varias etapas que en caso de error deben ser rollbackeadas

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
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
                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}