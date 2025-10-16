using FluentValidation;
using Loop.Aplicacao.Comandos.GestorComandos.AtualizarGestor;

namespace Loop.Aplicacao.Validators.GestorComandos;

/// <summary>
/// Validador para o comando <see cref="AtualizarGestorCommand"/>.
/// </summary>
/// <remarks>
/// Responsabilidade:
/// - Garantir que os dados transportados pelo comando satisfaçam as pré-condições mínimas
///   antes de serem processados pelo handler ou pela camada de domínio.
///
/// Justificativa do design:
/// - Validar no nível da aplicação permite devolver erros claros ao cliente (HTTP 400)
///   sem acionar regras de domínio ou operações de persistência.
/// - Regras aqui são focadas em validade estrutural e obrigatoriedade; validações de negócio mais complexas
///   permanecem na entidade de domínio.
/// </remarks>
public class AtualizarGestorCommandValidator : AbstractValidator<AtualizarGestorCommand>
{
    /// <summary>
    /// Inicializa as regras de validação para <see cref="AtualizarGestorCommand"/>.
    /// </summary>
    /// <remarks>
    /// Cada regra é explicada com sua justificativa imediata:
    /// - Id é necessário para identificar o recurso a ser atualizado.
    /// - Nome e Setor são campos obrigatórios para que a atualização faça sentido no domínio.
    /// Mensagens personalizadas fornecem feedback direto ao cliente/consumidor da API.
    /// </remarks>
    public AtualizarGestorCommandValidator()
    {
        // Validação do identificador:
        // Justificativa: sem um ID válido o sistema não sabe qual recurso atualizar; evita operações ambíguas.
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("O ID do gestor é obrigatório.");

        // Validação do nome:
        // Justificativa: o nome é informação de identificação exibida em UI e relatórios;
        // exigir preenchimento evita persitir registros sem significado.
        RuleFor(x => x.Nome)
            .NotEmpty()
            .WithMessage("O campo Nome é obrigatório.");

        // Validação do setor:
        // Justificativa: setor é relevante para segmentação e regras de autorização;
        // exigir preenchimento impede inconsistências em permissões e relatórios.
        RuleFor(x => x.Setor)
            .NotEmpty()
            .WithMessage("O campo Setor é obrigatório.");
    }
}