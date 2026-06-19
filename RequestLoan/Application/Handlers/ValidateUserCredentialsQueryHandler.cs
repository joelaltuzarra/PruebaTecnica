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
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Name == request.Username, cancellationToken);

            if (user != null && BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                return user;
            }

            return null;
        }
    }
}