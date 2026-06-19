using FluentValidation;
using PruebaTecnica.Application.DTOs;

namespace PruebaTecnica.Application.Validators
{
    public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestDtoValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("El username/email es obligatorio.")
                .EmailAddress().WithMessage("El username debe ser un formato de email válido.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contraseña es obligatoria.");
        }
    }
}