using MediatR;

namespace PruebaTecnica.Application.Commands
{
    public class CreateUserCommand : IRequest<long>
    {
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // Default Role
    }
}