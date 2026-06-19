using MediatR;
using PruebaTecnica.Application.DTOs;

namespace PruebaTecnica.Application.Queries
{
    public class GetUserLoansQuery : IRequest<List<LoanDto>>
    {
        public long UserId { get; set; }
    }
}