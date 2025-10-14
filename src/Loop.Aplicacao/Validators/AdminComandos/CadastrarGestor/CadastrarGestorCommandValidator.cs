using FluentValidation;
using Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor;

namespace Loop.Aplicacao.Validators.AdminComandos.CadastrarGestor;

public class CadastrarGestorCommandValidator : AbstractValidator<CadastrarGestorCommand>
{
    public CadastrarGestorCommandValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("O campo Nome é obrigatório.");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O campo e-mail é obrigatório.")
            .EmailAddress().WithMessage("O email fornecido não é válido.");
            
        RuleFor(x => x.Setor).NotEmpty().WithMessage("O campo Setor é obrigatório.");
    }
}