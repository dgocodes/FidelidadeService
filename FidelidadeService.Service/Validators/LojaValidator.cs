using FidelidadeService.Domain.Entities;
using FluentValidation;

namespace FidelidadeService.Service.Validators
{
    public class LojaValidator : AbstractValidator<Loja>
    {
        public LojaValidator()
        {
            RuleFor(a => a.Chave)
                .NotEmpty()
                .WithMessage("Informe a chave");
        }
    }
}
