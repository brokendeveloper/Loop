using Loop.Dominio.Exceptions;
using Loop.Dominio.Interfaces;
using System.Threading;
using System.Threading.Tasks;
using Loop.Aplicacao.Interfaces.Mediator;

namespace Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor
{
    /// <summary>
    /// Manipulador responsável por processar o comando de cadastro de um novo gestor.
    /// Realiza validações, integrações externas e garante a persistência dos dados de forma transacional.
    /// </summary>
    public class CadastrarGestorCommandHandler : IRequestHandler<CadastrarGestorCommand, int>
    {
        /// <summary>
        /// Repositório para acesso e manipulação de dados de administradores.
        /// Utilizado para buscar o administrador responsável e persistir alterações.
        /// </summary>
        private readonly IAdminRepositorio _adminRepositorio;

        /// <summary>
        /// Serviço externo de autenticação utilizado para validar a existência do usuário a ser cadastrado como gestor.
        /// Garante que apenas usuários válidos sejam cadastrados no sistema.
        /// </summary>
        private readonly IAutenticacaoExternaServico _autenticacaoExternaServico;

        /// <summary>
        /// Unidade de trabalho responsável por garantir que todas as operações de persistência ocorram em uma única transação.
        /// Assegura a integridade dos dados em caso de falhas.
        /// </summary>
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Inicializa uma nova instância do manipulador de comando de cadastro de gestor.
        /// Injeta as dependências necessárias para acesso a dados, autenticação externa e controle transacional.
        /// </summary>
        /// <param name="adminRepositorio">Repositório de administradores.</param>
        /// <param name="autenticacaoExternaServico">Serviço de autenticação externa.</param>
        /// <param name="unitOfWork">Unidade de trabalho para controle transacional.</param>
        public CadastrarGestorCommandHandler(
            IAdminRepositorio adminRepositorio,
            IAutenticacaoExternaServico autenticacaoExternaServico,
            IUnitOfWork unitOfWork)
        {
            _adminRepositorio = adminRepositorio;
            _autenticacaoExternaServico = autenticacaoExternaServico;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Processa o comando de cadastro de um novo gestor.
        /// Valida a existência do administrador, verifica o usuário externo, adiciona o gestor e persiste as alterações de forma transacional.
        /// </summary>
        /// <param name="request">Comando contendo os dados do novo gestor.</param>
        /// <param name="cancellationToken">Token para cancelamento da operação assíncrona.</param>
        /// <returns>Retorna o identificador do gestor cadastrado.</returns>
        /// <exception cref="RecursoNaoEncontradoException">
        /// Lançada caso o administrador ou o usuário externo não sejam encontrados.
        /// </exception>
        public async Task<int> Handle(CadastrarGestorCommand request, CancellationToken cancellationToken)
        {
            // Busca o administrador responsável pelo novo gestor.
            var admin = await _adminRepositorio.BuscarPorIdAsync(request.AdminId);
            if (admin == null)
                throw new RecursoNaoEncontradoException("Administrador não encontrado.");

            // Verifica se o usuário existe no serviço de autenticação externa.
            var usuarioExterno = await _autenticacaoExternaServico.BuscarUsuarioExternoPorEmailAsync(request.Email);
            if (usuarioExterno == null)
                throw new RecursoNaoEncontradoException("Usuário não encontrado no serviço de autenticação.");

            // Adiciona o novo gestor à entidade Admin em memória.
            var novoGestor = admin.AdicionarGestor(request.Nome, request.Email, usuarioExterno.Id, request.Setor);

            // Atualiza o administrador no repositório para refletir a adição do novo gestor.
            await _adminRepositorio.AtualizarAsync(admin);

            // Persiste todas as alterações em uma única transação para garantir a integridade dos dados.
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Retorna o identificador do novo gestor cadastrado.
            return novoGestor.Id;
        }
    }
}