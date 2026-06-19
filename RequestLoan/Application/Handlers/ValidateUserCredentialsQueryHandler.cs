using MediatR;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Domain;
using PruebaTecnica.Infrastructure;

namespace PruebaTecnica.Application.Handlers
{
    public class ValidateUserCredentialsQueryHandler : IRequestHandler<Queries.ValidateUserCredentialsQuery, User?>
    {
        private readonly LoanBankDB _context;

        public ValidateUserCredentialsQueryHandler(LoanBankDB context)
        {
            _context = context;
        }

        public async Task<User?> Handle(Queries.ValidateUserCredentialsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Name == request.Username && u.Password == request.Password, cancellationToken);
        }
    }
}