using MediatR;
using Microsoft.Extensions.Caching.Memory;
using PruebaTecnica.Domain.Factories;
using PruebaTecnica.Infrastructure;

namespace PruebaTecnica.Application.Handlers
{
    public class RequestLoanCommandHandler : IRequestHandler<Commands.RequestLoanCommand, long>
    {
        private readonly LoanBankDB _context;
        private readonly IMemoryCache _cache;

        public RequestLoanCommandHandler(LoanBankDB context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<long> Handle(Commands.RequestLoanCommand request, CancellationToken cancellationToken)
        {
            var loanRequest = LoanRequestFactory.CreateLoanRequest(request.UserId, request.Amount, request.TermInMonths);

            _context.LoanRequests.Add(loanRequest);
            await _context.SaveChangesAsync(cancellationToken);

            _cache.Remove($"UserLoans_{request.UserId}");
            _cache.Remove("AllLoans_Admin");

            return loanRequest.Id;
        }
    }
}