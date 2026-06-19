using MediatR;
using PruebaTecnica.Application.DTOs;
using System.Collections.Generic;

namespace PruebaTecnica.Application.Queries
{
    public class GetAllLoansQuery : IRequest<List<LoanDto>>
    {
    }
}