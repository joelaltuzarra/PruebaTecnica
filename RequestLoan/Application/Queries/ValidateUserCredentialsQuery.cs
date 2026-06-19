using MediatR;
using PruebaTecnica.Domain;

namespace PruebaTecnica.Application.Queries
{
    public class ValidateUserCredentialsQuery : IRequest<User?>
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}