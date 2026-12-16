using FluentValidation;

namespace PalhasAPI.Application.Auth.Commands.CriarUsuario
{
    public class CriarUsuarioValidator : AbstractValidator<CriarUsuarioCommand>
    {
        public CriarUsuarioValidator()
        {
            RuleFor(x => x.Nome)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Nome é obrigatório.")
                .MaximumLength(150).WithMessage("Nome deve ter no máximo 150 caracteres");


            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("E-mail é obrigatório")
                .EmailAddress().WithMessage("Email inválido");

            RuleFor(x => x.Senha)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Senha é obrigatória")
                .MinimumLength(6).WithMessage("Senha deve ter no mínimo 6 caracateres");
        }
    }
}
