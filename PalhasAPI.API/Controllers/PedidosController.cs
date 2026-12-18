using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalhasAPI.Application.Pedidos.Commands.AtualizarStatusPedido;
using PalhasAPI.Application.Pedidos.Commands.CriarPedido;
using PalhasAPI.Application.Pedidos.DTOs;
using PalhasAPI.Application.Pedidos.Queries.BuscarPedidoPorId;
using PalhasAPI.Application.Pedidos.Queries.ListarPedidos;

namespace PalhasAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PedidosController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<IActionResult> Listar(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanhoPagina = 10,
            CancellationToken cancellationToken = default
        )
        {
            var resultado = await _mediator.Send(new ListarPedidosQuery(pagina, tamanhoPagina), cancellationToken);
            return Ok(resultado);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> BuscarPorId(Guid id, CancellationToken cancellationToken)
        {
            var resultado = await _mediator.Send(new BuscarPedidoPorIdQuery(id), cancellationToken);

            return Ok(resultado);
        }


        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarPedidoCommand command, CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(BuscarPorId), new { id }, new { id });
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> AtualizarStatus(Guid id, [FromBody] AtualizarStatusDto body, CancellationToken cancellationToken)
        {
            var command =  new AtualizarStatusPedidoCommand(id, body.NovoStatus);

            await _mediator.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
