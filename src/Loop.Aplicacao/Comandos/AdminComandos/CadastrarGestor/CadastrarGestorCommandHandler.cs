using Loop.Dominio.Exceptions;
using Loop.Dominio.Interfaces;
using System.Threading;
using System.Threading.Tasks;
using Loop.Aplicacao.Interfaces.Mediator;

namespace Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor
{
    /// <summary>
    /// Manipulador do comando de cadastro de um novo gestor.
    /// </summary>
    /// <remarks>
    /// Responsabilidades principais:
    /// - Validar pré-condições necessárias para criar um gestor (existência do administrador e do usuário no serviço externo).
    /// - Delegar a lógica de criação de gestor para a entidade de domínio (o que preserva regras de negócio e invariantes no modelo de domínio).
    /// - Persistir as alterações usando a <see cref="IUnitOfWork"/> para garantir que todas as operações de escrita ocorram em uma única transação.
    /// 
    /// Justificativas de design:
    /// - A validação de existência do administrador e do usuário externo é feita aqui porque envolve coordenação entre repositório e serviço externo.
    /// - A criação do gestor é delegada ao agregado de administrador para manter regras de negócio concentradas na camada de domínio.
    /// - A chamada para atualizar o repositório foi removida deliberadamente porque o agregado já foi modificado em memória; a persistência é feita explicitamente pela unidade de trabalho.
    /// </remarks>
    public class CadastrarGestorCommandHandler : IRequestHandler<CadastrarGestorCommand, int>
    {
        /// <summary>
        /// Repositório para acesso e manipulação de dados de administradores.
        /// </summary>
        /// <remarks>
        /// Utilizado para carregar o administrador junto com seus gestores existentes.
        /// Carregar o agregado completo é importante para que a entidade de domínio possa validar restrições (por exemplo, evitar duplicação de e-mails entre gestores).
        /// </remarks>
        private readonly IAdminRepositorio _adminRepositorio;

        /// <summary>
        /// Serviço responsável por consultar usuários no provedor externo de autenticação.
        /// </summary>
        /// <remarks>
        /// Usado para confirmar que o e-mail fornecido corresponde a um usuário válido no serviço de autenticação antes de criar o gestor localmente.
        /// </remarks>
        private readonly IAutenticacaoExternaServico _autenticacaoExternaServico;

        /// <summary>
        /// Unidade de trabalho que coordena a persistência transacional.
        /// </summary>
        /// <remarks>
        /// Assegura que todas as alterações feitas no agregado sejam gravadas atomically. Se ocorrer algum erro antes do SaveChangesAsync, nada é persistido.
        /// </remarks>
        private readonly IUnitOfWork _unitOfWork;

        /// <summary>
        /// Inicializa uma nova instância de <see cref="CadastrarGestorCommandHandler"/>.
        /// </summary>
        /// <param name="adminRepositorio">Repositório de administradores. Deve estar pronto para carregar agregados com seus relacionamentos.</param>
        /// <param name="autenticacaoExternaServico">Serviço de autenticação externa. Deve fornecer método para consultar usuário por e-mail.</param>
        /// <param name="unitOfWork">Unidade de trabalho para persistência transacional.</param>
        /// <remarks>
        /// Observação: as dependências aqui são necessárias e esperadas não nulas. Em camadas superiores (composition root) o contêiner de DI deve garantir isso.
        /// </remarks>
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
        /// </summary>
        /// <param name="request">Comando contendo os dados do gestor a ser criado (AdminId, Nome, Email, Setor).</param>
        /// <param name="cancellationToken">Token para suportar cancelamento da operação assíncrona.</param>
        /// <returns>Retorna o identificador inteiro do gestor recém-criado.</returns>
        /// <exception cref="RecursoNaoEncontradoException">
        /// - Se o administrador identificado por <see cref="CadastrarGestorCommand.AdminId"/> não for encontrado no repositório.
        /// - Se o usuário com o e-mail fornecido não existir no serviço de autenticação externa.
        /// </exception>
        /// <remarks>
        /// Etapas executadas (explicadas e justificadas):
        /// 1. Carregar o agregado administrador (com gestores) para que as regras de negócio do agregado possam ser aplicadas (por exemplo, validação de duplicidade).
        /// 2. Consultar o serviço externo para garantir que o e-mail corresponde a um usuário vigente no provedor de autenticação.
        /// 3. Delegar a criação do gestor ao agregado administrador, preservando invariantes de domínio dentro da entidade.
        /// 4. Persistir todas as mudanças usando a unidade de trabalho. Não é necessária uma chamada explícita de _adminRepositorio.AtualizarAsync porque a infraestrutura de persistência deve detectar alterações no agregado carregado; a unidade de trabalho controla a transação.
        /// 5. Retornar o id do gestor criado.
        /// 
        /// Observação sobre cancelamento: o método permite cancelamento via <paramref name="cancellationToken"/> ao salvar as alterações; operações de I/O assíncronas devem observar o token conforme suportado pela infraestrutura.
        /// </remarks>
        public async Task<int> Handle(CadastrarGestorCommand request, CancellationToken cancellationToken)
        {
            // 1. Carrega o administrador com seus gestores para que a entidade de domínio possa aplicar regras locais.
            var admin = await _adminRepositorio.BuscarPorIdComGestoresAsync(request.AdminId);
            if (admin == null)
                // Lançamos uma exceção específica de recurso não encontrado para que a camada superior possa traduzir para 404 ou resposta equivalente.
                throw new RecursoNaoEncontradoException("Administrador não encontrado.");

            // 2. Valida existência do usuário no serviço de autenticação externa.
            //    Isso evita criar um gestor local sem um usuário vinculado no provedor externo.
            var usuarioExterno = await _autenticacaoExternaServico.BuscarUsuarioExternoPorEmailAsync(request.Email);
            if (usuarioExterno == null)
                throw new RecursoNaoEncontradoException("Usuário não encontrado no serviço de autenticação.");

            // 3. Delegamos a lógica de criação ao agregado (Admin). A entidade administra suas próprias regras (por exemplo: evitar duplicatas, validar dados do gestor).
            var novoGestor = admin.AdicionarGestor(request.Nome, request.Email, usuarioExterno.Id, request.Setor);

            // 4. Persistimos as alterações de forma transacional.
            //    Comentário importante: não é necessário chamar um método de atualização explícito no repositório se a implementação do repositório/ORM estiver rastreando o agregado carregado.
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // 5. Retornamos o identificador do gestor criado para que o chamador possa referenciá-lo.
            return novoGestor.Id;
        }
    }
}