using FluentValidation;
using Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor;

namespace Loop.Aplicacao.Validators.AdminComandos.CadastrarGestor;

public class CadastrarGestorCommandValidator : AbstractValidator<CadastrarGestorCommand>
{
    public CadastrarGestorCommandValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().WithMessage("O nome é obrigatório.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress()
            .WithMessage("O email fornecido não é válido.");
    }
}