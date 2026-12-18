using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalhasAPI.Application.Financeiro.Commands.CriarConta;
using PalhasAPI.Application.Financeiro.Commands.MarcarComoPago;
using PalhasAPI.Application.Financeiro.Queries.BuscarPorId;
using PalhasAPI.Application.Financeiro.Queries.ListarContas;
using PalhasAPI.Domain.Enum;

namespace PalhasAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FinanceiroController : ControllerBase
    {
        private readonly IMediator _mediator;


        public FinanceiroController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<IActionResult> Listar(
            [FromQuery] TipoConta? tipo,
            [FromQuery] bool? pago,
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanhoPagina = 10,
            CancellationToken cancellationToken = default
        )
        {
            var resultado = await _mediator.Send(new ListarContasQuery(tipo, pago, pagina, tamanhoPagina), cancellationToken);
            return Ok(resultado);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> BuscarPorId(Guid id, CancellationToken cancellationToken)
        {
            var resultado = await _mediator.Send(new BuscarContaPorIdQuery(id), cancellationToken);
            return Ok(resultado);
        }


        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarContaCommand command, CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(BuscarPorId), new { id }, new { id });
        }


        [HttpPatch("{id:guid}/pagar")]
        public async Task<IActionResult> MarcarComoPago(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new MarcarComoPagoCommand(id), cancellationToken);
            return NoContent();
        }

    }
}
