using MediatR;

namespace PruebaTecnica.Application.Loan
{
    public class ApplyForLoanCommandHandler : IRequestHandler<ApplyForLoanCommand>
    {
        public Task Handle(ApplyForLoanCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
