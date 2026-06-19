using MediatR;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Domain;
using PruebaTecnica.Infrastructure;

namespace PruebaTecnica.Application.Handlers
{
    public class GetUserLoansQueryHandler : IRequestHandler<Queries.GetUserLoansQuery, List<LoanRequest>>
    {
        private readonly LoanBankDB _context;

        public GetUserLoansQueryHandler(LoanBankDB context)
        {
            _context = context;
        }

        public async Task<List<LoanRequest>> Handle(Queries.GetUserLoansQuery request, CancellationToken cancellationToken)
        {
            return await _context.LoanRequests
                .Where(x => x.UserId == request.UserId)
                .ToListAsync(cancellationToken);
        }
    }
}