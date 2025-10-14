using Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor;
using Loop.Aplicacao.Interfaces.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Loop.API.Controllers;

/// <summary>
/// Endpoints relacionados às operações do Administrador.
/// </summary>
[ApiController]
[Route("api/v1/admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    /// <summary>
    /// Cadastra um novo Gestor no sistema.
    /// </summary>
    /// <remarks>
    /// O e-mail fornecido deve corresponder a um usuário já existente no serviço de autenticação externo.
    /// </remarks>
    /// <param name="command">Dados para a criação do novo Gestor.</param>
    /// <returns>Retorna a localização do novo recurso criado.</returns>
    /// <response code="201">Retorna se o Gestor foi criado com sucesso.</response>
    /// <response code="400">Retorna se os dados fornecidos são inválidos.</response>
    /// <response code="409">Retorna se já existe um Gestor com o e-mail fornecido.</response>
    [HttpPost("cadastrar-gestor")]
    public async Task<IActionResult> CadastrarGestor([FromBody] CadastrarGestorCommand command)
    {
        var gestorId = await _mediator.Send(command);
        
        return CreatedAtAction(nameof(CadastrarGestor), new { gestorId }, command);
    }
}