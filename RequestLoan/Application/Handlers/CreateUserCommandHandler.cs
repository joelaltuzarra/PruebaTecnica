using MediatR;
using PruebaTecnica.Domain.Factories;
using PruebaTecnica.Infrastructure;

namespace PruebaTecnica.Application.Handlers
{
    public class CreateUserCommandHandler : IRequestHandler<Commands.CreateUserCommand, long>
    {
        private readonly LoanBankDB _context;

        public CreateUserCommandHandler(LoanBankDB context)
        {
            _context = context;
        }

        public async Task<long> Handle(Commands.CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = UserFactory.CreateUser(request.Name, request.Password, request.Role);

            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            return user.Id;
        }
    }
}