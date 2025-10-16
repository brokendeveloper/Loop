using Loop.Aplicacao.Comandos.GestorComandos.AtualizarGestor;
using Loop.Aplicacao.Interfaces.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Loop.API.Controllers;

[ApiController]
[Route("api/v1/gestores")]
public class GestorController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public GestorController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarGestor(int id, [FromBody] AtualizarGestorCommand command)
    {
        command.Id = id;
        
        await _mediator.Send(command);
        
        return NoContent();
    }
}