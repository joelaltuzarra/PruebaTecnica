using MediatR;
using PruebaTecnica.Domain;

namespace PruebaTecnica.Application.Queries
{
    public class GetUserLoansQuery : IRequest<List<LoanRequest>>
    {
        public long UserId { get; set; }
    }
}