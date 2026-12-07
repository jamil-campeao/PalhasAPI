using FluentValidation;

namespace PalhasAPI.Application.Financeiro.Commands.CriarConta
{
    public class CriarContaValidator : AbstractValidator<CriarContaCommand>
    {
        public CriarContaValidator()
        {
            RuleFor(x => x.Descricao)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Descrição é obrigatória")
                .MaximumLength(300).WithMessage("Descrição deve ter no máximo 300 caracteres");

            RuleFor(x => x.Valor)
                .GreaterThan(0).WithMessage("Valor deve ser maior que zero");

            RuleFor(x => x.Tipo)
                .IsInEnum().WithMessage("Tipo de conta inválido");

            RuleFor(x => x.Vencimento)
                .NotEmpty().WithMessage("Vencimento é obrigatório");

            RuleFor(x => x.Categoria)
                .MaximumLength(100).WithMessage("Categoria deve ter no máximo 100 caracteres")
                .When(x => x.Categoria != null);
        }
    }
}
