using FidelidadeService.Domain.Entities;
using FluentValidation;

namespace FidelidadeService.Service.Validators
{
    public class SaldoValidator : AbstractValidator<Saldo>
    {
        public SaldoValidator()
        {
            RuleFor(a => a.Cliente)
                .NotEmpty()
                .WithMessage("Informe o cliente");
        }
    }
}
