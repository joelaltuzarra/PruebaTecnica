using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PruebaTecnica.Application.DTOs;
using PruebaTecnica.Infrastructure;

namespace PruebaTecnica.Application.Handlers
{
    public class GetUserLoansQueryHandler : IRequestHandler<Queries.GetUserLoansQuery, List<LoanDto>>
    {
        private readonly LoanBankDB _context;
        private readonly IMemoryCache _cache;

        public GetUserLoansQueryHandler(LoanBankDB context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<List<LoanDto>> Handle(Queries.GetUserLoansQuery request, CancellationToken cancellationToken)
        {
            string cacheKey = $"UserLoans_{request.UserId}";

            if (!_cache.TryGetValue(cacheKey, out List<LoanDto>? cachedLoans))
            {
                cachedLoans = await _context.LoanRequests
                    .Where(x => x.UserId == request.UserId)
                    .Join(_context.Users,
                          loan => loan.UserId,
                          user => user.Id,
                          (loan, user) => new LoanDto
                          {
                              Id = loan.Id,
                              Amount = loan.Amount,
                              TermInMonths = loan.TermInMonths,
                              State = loan.State == 0
                                  ? "Pendiente"
                                  : loan.State == 1
                                      ? "Aprobado"
                                      : loan.State == 2
                                          ? "Rechazado"
                                          : "Desconocido",
                              UserName = user.Name
                          })
                    .ToListAsync(cancellationToken);

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(2));

                _cache.Set(cacheKey, cachedLoans, cacheEntryOptions);
            }

            return cachedLoans ?? new List<LoanDto>();
        }
    }
}