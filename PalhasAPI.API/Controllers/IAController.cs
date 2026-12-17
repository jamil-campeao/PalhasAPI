using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PalhasAPI.Application.IA.Commands.EnviarMensagem;
using PalhasAPI.Application.IA.DTOs;

namespace PalhasAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IAController : ControllerBase
    {
        private readonly IMediator _mediator;

        public IAController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] MensagemDto dto, CancellationToken cancellationToken)
        {
            var resultado = await _mediator.Send(new EnviarMensagemCommand(dto.Mensagem), cancellationToken);
            return Ok(resultado);
        }
    }
}
