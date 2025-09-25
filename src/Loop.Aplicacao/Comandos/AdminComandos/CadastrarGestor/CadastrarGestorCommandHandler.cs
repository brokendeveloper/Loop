// -----------------------------------------------------------------------------
//  CadastrarGestorCommandHandler.cs
// -----------------------------------------------------------------------------
//  Este arquivo define o manipulador de comando responsável por cadastrar um novo
//  gestor no sistema Loop. O padrão Command Handler, aliado ao MediatR, promove
//  separação de responsabilidades, facilitando testes, manutenção e evolução do código.
// -----------------------------------------------------------------------------

using Loop.Aplicacao.Interfaces.Mediator;
using Loop.Dominio.Entidades;
using Loop.Dominio.Interfaces;


namespace Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor;

/// <summary>
/// Manipulador do comando <see cref="CadastrarGestorCommand"/>.
/// <para>
/// Responsável por orquestrar o processo de cadastro de um novo gestor, garantindo:
/// <list type="bullet">
///   <item>Validação da existência do administrador solicitante.</item>
///   <item>Verificação de unicidade do e-mail do gestor.</item>
///   <item>Confirmação da existência do usuário externo na autenticação externa.</item>
///   <item>Criação e persistência do novo gestor.</item>
/// </list>
/// O uso do padrão Command Handler, junto ao MediatR, permite desacoplar a lógica de negócio
/// da infraestrutura, tornando o código mais testável e organizado.
/// </para>
/// </summary>
public class CadastrarGestorCommandHandler : IRequestHandler<CadastrarGestorCommand, int>
{
    /// <summary>
    /// Repositório de administradores, utilizado para validar a existência do admin solicitante.
    /// </summary>
    private readonly IAdminRepositorio _adminRepositorio;
    /// <summary>
    /// Repositório de gestores, utilizado para verificar unicidade e persistir o novo gestor.
    /// </summary>
    private readonly IGestorRepositorio _gestorRepositorio;
    /// <summary>
    /// Serviço de autenticação externa, utilizado para validar a existência do usuário externo.
    /// </summary>
    private readonly IAutenticacaoExternaServico _autenticacaoExternaServico;
    
    /// <summary>
    /// Inicializa uma nova instância de <see cref="CadastrarGestorCommandHandler"/>.
    /// <para>
    /// Os repositórios e serviços são injetados para promover o princípio da inversão de dependência,
    /// facilitando testes e manutenção.
    /// </para>
    /// </summary>
    /// <param name="adminRepositorio">Repositório de administradores.</param>
    /// <param name="gestorRepositorio">Repositório de gestores.</param>
    /// <param name="autenticacaoExternaServico">Serviço de autenticação externa.</param>
    public CadastrarGestorCommandHandler(
        IAdminRepositorio adminRepositorio, IGestorRepositorio gestorRepositorio,
        IAutenticacaoExternaServico autenticacaoExternaServico
        )
    {
        _adminRepositorio = adminRepositorio;
        _gestorRepositorio = gestorRepositorio;
        _autenticacaoExternaServico = autenticacaoExternaServico;
    }

    /// <summary>
    /// Manipula o comando de cadastro de gestor.
    /// <para>
    /// Executa as seguintes etapas:
    /// <list type="number">
    ///   <item>Valida se o administrador existe.</item>
    ///   <item>Verifica se já existe um gestor com o e-mail informado.</item>
    ///   <item>Valida a existência do usuário externo na autenticação externa.</item>
    ///   <item>Cria e persiste o novo gestor.</item>
    ///   <item>Retorna o identificador do gestor cadastrado.</item>
    /// </list>
    /// Cada etapa lança exceções com mensagens claras em caso de falha, facilitando o diagnóstico de erros.
    /// </para>
    /// </summary>
    /// <param name="request">Comando contendo os dados do novo gestor.</param>
    /// <param name="cancellationToken">Token para cancelamento da operação assíncrona.</param>
    /// <returns>Identificador do gestor cadastrado.</returns>
    /// <exception cref="Exception">Lançada caso alguma validação falhe.</exception>
    public async Task<int> Handle(CadastrarGestorCommand request, CancellationToken cancellationToken)
    {
        // 1. Valida se o administrador existe
        var admin = await _adminRepositorio.BuscarPorIdAsync(request.AdminId);
        if (admin == null)
        {
            // Exceção lançada para garantir que apenas administradores válidos possam cadastrar gestores
            throw new Exception("Admin não encontrado");
        }
        
        // 2. Verifica se já existe um gestor com o e-mail informado
        var gestorExistente = await _gestorRepositorio.BuscarPorEmailAsync(request.Email);
        if (gestorExistente != null)
        {
            // Exceção lançada para garantir unicidade do e-mail de gestor
            throw new Exception("Já existe um gestor cadastrado com esse email");
        }
        
        // 3. Valida a existência do usuário externo na autenticação externa
        var usuarioExterno = await _autenticacaoExternaServico.BuscarUsuarioExternoPorEmailAsync(request.Email);
        if (usuarioExterno == null)
        {
            // Exceção lançada para garantir que apenas usuários externos válidos possam ser gestores
            throw new Exception("Usuário externo não encontrado na autenticação externa");
        }

        // 4. Cria o novo gestor com os dados validados
        var novoGestor = new Gestor(
            nome: request.Nome,
            email: request.Email,
            idExterno: usuarioExterno.Id,
            adminId: admin.Id
        );
        
        // 5. Persiste o novo gestor no repositório
        var gestorSalvo = await _gestorRepositorio.AdicionarAsync(novoGestor);
        
        // 6. Retorna o identificador do gestor cadastrado
        return gestorSalvo.Id;
    }
}