using MediatR;
using Microsoft.Extensions.Caching.Memory;
using PruebaTecnica.Infrastructure;

namespace PruebaTecnica.Application.Handlers
{
    public class ProcessLoanCommandHandler : IRequestHandler<Commands.ProcessLoanCommand, bool>
    {
        private readonly LoanBankDB _context;
        private readonly IMemoryCache _cache;

        public ProcessLoanCommandHandler(LoanBankDB context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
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

                _cache.Remove($"UserLoans_{loan.UserId}");
                _cache.Remove("AllLoans_Admin");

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