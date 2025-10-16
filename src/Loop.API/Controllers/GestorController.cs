using System;
using System.Threading.Tasks;
using Loop.Aplicacao.Comandos.GestorComandos.AtualizarGestor;
using Loop.Aplicacao.Interfaces.Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Loop.API.Controllers
{
    /// <summary>
    /// Controller responsável por operações HTTP relacionadas a gestores.
    /// </summary>
    /// <remarks>
    /// Justificativa:
    /// - Separar a camada de transporte (API) da aplicação permite que a lógica de domínio permaneça testável e isolada.
    /// - Este controlador expõe endpoints HTTP que traduzem requests em comandos para o mediador.
    /// - Documentação aqui faz-se escrita de forma explícita para que até desenvolvedores iniciantes entendam o propósito de cada ação.
    /// </remarks>
    [ApiController]
    [Route("api/v1/gestores")]
    public class GestorController : ControllerBase
    {
        /// <summary>
        /// Mediador usado para enviar comandos/consultas à camada de aplicação.
        /// </summary>
        /// <remarks>
        /// Justificativa: usar um mediador (padrão mediator) desacopla o controlador das implementações dos handlers,
        /// facilitando a testabilidade e injeção de dependências.
        /// </remarks>
        private readonly IMediator _mediator;

        /// <summary>
        /// Cria uma nova instância de <see cref="GestorController"/>.
        /// </summary>
        /// <param name="mediator">Instância do mediador para encaminhar comandos. Não pode ser nula.</param>
        /// <exception cref="ArgumentNullException">Lançada quando <paramref name="mediator"/> é nulo.</exception>
        /// <remarks>
        /// Justificativa: validar dependências no construtor falha cedo se o contêiner de IoC estiver mal configurado,
        /// evitando erros em runtime espalhados por métodos do controlador.
        /// </remarks>
        public GestorController(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        /// <summary>
        /// Atualiza os dados básicos de um gestor identificado pelo caminho.
        /// </summary>
        /// <param name="id">Identificador do gestor fornecido na rota. Deve ser um inteiro válido (> 0).</param>
        /// <param name="command">Comando contendo os novos valores para o gestor (corpo da requisição).</param>
        /// <returns>
        /// Retorna 204 No Content quando a atualização ocorrer com sucesso.
        /// Pode retornar 400 quando o corpo da requisição for inválido ou ausente.
        /// </returns>
        /// <response code="204">Atualização realizada com sucesso; sem conteúdo retornado.</response>
        /// <response code="400">Requisição inválida (por exemplo, corpo nulo).</response>
        /// <response code="404">Recurso não encontrado (delegado ao handler / camada de aplicação).</response>
        /// <remarks>
        /// Passo a passo e justificativas:
        /// 1. O método recebe o id pela rota e o comando pelo corpo JSON. Para evitar discrepância, o id da rota é
        ///    atribuído explicitamente ao comando antes de enviá-lo ao mediador.
        /// 2. Verificação do corpo: se <paramref name="command"/> for nulo, retorna 400 ao invés de permitir uma NRE,
        ///    tornando a resposta mais clara para o cliente e evitando stack traces desnecessários.
        /// 3. O controlador não aplica regras de negócio: ele delega a validação e persistência ao handler apropriado,
        ///    mantendo responsabilidades bem definidas (Single Responsibility Principle).
        /// 4. Ao finalizar, retorna 204 para indicar sucesso sem conteúdo conforme convenção para operações PUT sem payload de resposta.
        /// </remarks>
        [HttpPut("{id:int}")]
        [Produces("application/json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AtualizarGestor(int id, [FromBody] AtualizarGestorCommand command)
        {
            // Evita NRE e fornece resposta HTTP adequada quando o corpo da requisição está ausente.
            if (command == null)
            {
                return BadRequest(new { message = "Corpo da requisição obrigatório." });
            }

            // Garantir que o id da rota prevaleça sobre qualquer valor no corpo.
            command.Id = id;

            // Delegar o processamento ao mediador; o handler fará validações de negócio e persistência.
            await _mediator.Send(command);

            // Convenção HTTP: PUT bem-sucedido com sem conteúdo retornado.
            return NoContent();
        }
    }
}