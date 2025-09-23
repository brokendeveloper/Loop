using Loop.Dominio.Entidades;
using Loop.Dominio.Interfaces;
using MediatR;

namespace Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor;

public class CadastrarGestorCommandHandler : IRequestHandler<CadastrarGestorCommand, int>
{
    private readonly IAdminRepositorio _adminRepositorio;
    private readonly IGestorRepositorio _gestorRepositorio;
    private readonly IAutenticacaoExternaServico _autenticacaoExternaServico;
    
    public CadastrarGestorCommandHandler(
        IAdminRepositorio adminRepositorio, IGestorRepositorio gestorRepositorio,
        IAutenticacaoExternaServico autenticacaoExternaServico
        )
    {
        _adminRepositorio = adminRepositorio;
        _gestorRepositorio = gestorRepositorio;
        _autenticacaoExternaServico = autenticacaoExternaServico;
    }

    public async Task<int> Handle(CadastrarGestorCommand request, CancellationToken cancellationToken)
    {
        var admin = await _adminRepositorio.BuscarPorIdAsync(request.AdminId);
        if (admin == null)
        {
            throw new Exception("Admin não encontrado");
        }
        
        var gestorExistente = await _gestorRepositorio.BuscarPorEmailAsync(request.Email);
        if (gestorExistente != null)
        {
            throw new Exception("Já existe um gestor cadastrado com esse email");
        }
        
        var usuarioExterno = await _autenticacaoExternaServico.BuscarUsuarioExternoPorEmailAsync(request.Email);
        if (usuarioExterno == null)
        {
            throw new Exception("Usuário externo não encontrado na autenticação externa");
        }

        var novoGestor = new Gestor(
            nome: request.Nome,
            email: request.Email,
            idExterno: usuarioExterno.Id,
            adminId: admin.Id
        );
        
        var gestorSalvo = await _gestorRepositorio.AdicionarAsync(novoGestor);
        
        return gestorSalvo.Id;
    }
}