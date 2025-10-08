using Loop.Aplicacao.Comandos.AdminComandos.CadastrarGestor;
using Loop.Aplicacao.Interfaces.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Loop.API.Controllers;

[ApiController]
[Route("api/v1/admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpPost("cadastrar-gestor")]
    public async Task<IActionResult> CadastrarGestor([FromBody] CadastrarGestorCommand command)
    {
        var gestorId = await _mediator.Send(command);
        
        return CreatedAtAction(nameof(CadastrarGestor), new { gestorId }, command);
    }
}