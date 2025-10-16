using System;
using System.Threading;
using System.Threading.Tasks;
using Loop.Aplicacao.Interfaces.Mediator;
using Loop.Dominio.Exceptions;
using Loop.Dominio.Interfaces;

namespace Loop.Aplicacao.Comandos.GestorComandos.AtualizarGestor
{
    /// <summary>
    /// Manipulador do comando de atualização de um gestor.
    /// </summary>
    /// <remarks>
    /// Responsabilidades:
    /// - Validar dependências no construtor para garantir que a classe sempre esteja em um estado utilizável.
    /// - Recuperar a entidade Gestor do repositório.
    /// - Delegar a validação e alteração de estado para a própria entidade de domínio (<c>gestor.AtualizarInformacoes</c>).
    /// - Persistir as alterações por meio da unidade de trabalho.
    ///
    /// Justificativas:
    /// - Validar dependências cedo (construtor) evita falhas em runtime quando o handler é instanciado pelo contêiner de IoC.
    /// - Delegar regras ao domínio mantém as regras de negócio centralizadas e testáveis.
    /// - Checar o recurso e lançar <see cref="RecursoNaoEncontradoException"/> permite comunicação clara a camadas superiores.
    /// </remarks>
    public class AtualizarGestorCommandHandler : IRequestHandler<AtualizarGestorCommand, Unit>
    {
        private readonly IGestorRepositorio _gestorRepositorio;
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Cria uma nova instância do manipulador.
        /// </summary>
        /// <param name="gestorRepositorio">Repositório responsável por operações de leitura/escrita de gestores. Não pode ser nulo.</param>
        /// <param name="unitOfWork">Unidade de trabalho para persistência transacional. Não pode ser nula.</param>
        /// <exception cref="ArgumentNullException">Lançada quando qualquer dependência é nula.</exception>
        /// <remarks>
        /// Justificativa: lançar <see cref="ArgumentNullException"/> aqui falha rapidamente se o contêiner de IoC estiver mal configurado,
        /// evitando null checks espalhados pelo método <c>Handle</c>.
        /// </remarks>
        public AtualizarGestorCommandHandler(IGestorRepositorio gestorRepositorio, IUnitOfWork unitOfWork)
        {
            _gestorRepositorio = gestorRepositorio ?? throw new ArgumentNullException(nameof(gestorRepositorio));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <summary>
        /// Trata o comando de atualização de gestor.
        /// </summary>
        /// <param name="request">Comando contendo os dados de atualização. Não pode ser nulo.</param>
        /// <param name="cancellationToken">Token que permite cancelar a operação.</param>
        /// <returns><see cref="Unit.Value"/> quando a operação for concluída com sucesso.</returns>
        /// <exception cref="ArgumentNullException">Lançada quando <paramref name="request"/> é nulo.</exception>
        /// <exception cref="RecursoNaoEncontradoException">Lançada quando o gestor identificado por <c>request.Id</c> não existe.</exception>
        /// <exception cref="ValidacaoDominioException">
        /// Pode ser lançada quando a entidade de domínio rejeita as informações (por exemplo, nome vazio), 
        /// pois as validações de negócio ficam centralizadas na entidade.
        /// </exception>
        /// <remarks>
        /// Passo a passo:
        /// 1. Valida o parâmetro <paramref name="request"/> para evitar NRE e para tornar a intenção clara.
        /// 2. Respeita o <paramref name="cancellationToken"/> para permitir cancelamento oportuno.
        /// 3. Busca a entidade no repositório; se não encontrada, comunica claramente com uma exceção específica.
        /// 4. Usa o método de domínio <c>AtualizarInformacoes</c> para aplicar validações e regras de atualização.
        /// 5. Persiste as alterações usando a unidade de trabalho, propagando o mesmo <paramref name="cancellationToken"/>.
        /// </remarks>
        public async Task<Unit> Handle(AtualizarGestorCommand request, CancellationToken cancellationToken)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            // Permite cancelamento cooperativo o mais cedo possível.
            cancellationToken.ThrowIfCancellationRequested();

            var gestor = await _gestorRepositorio.BuscarPorIdAsync(request.Id);
            if (gestor == null)
            {
                // Lançar exceção específica torna o motivo do erro óbvio para camadas superiores (API, testes, etc).
                throw new RecursoNaoEncontradoException("Gestor não encontrado.");
            }

            // Delegar a validação e alteração de estado para a entidade de domínio mantém regras centralizadas.
            gestor.AtualizarInformacoes(request.Nome, request.Setor);

            // Persistir de forma transacional; repassa o token para permitir cancelamento durante I/O.
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}