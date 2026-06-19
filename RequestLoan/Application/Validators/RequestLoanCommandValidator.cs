using FluentValidation;
using PruebaTecnica.Application.Commands;

namespace PruebaTecnica.Application.Validators
{
    public class RequestLoanCommandValidator : AbstractValidator<RequestLoanCommand>
    {
        public RequestLoanCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("El ID del usuario es inválido.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("El monto del préstamo debe ser mayor a cero.");

            RuleFor(x => x.TermInMonths)
                .GreaterThan(0).WithMessage("El plazo en meses debe ser mayor a cero.");
        }
    }
}