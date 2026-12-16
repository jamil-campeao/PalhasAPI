using MediatR;
using Microsoft.AspNetCore.Mvc;
using PalhasAPI.Application.Auth.Commands.CriarUsuario;
using PalhasAPI.Application.Auth.Commands.Login;


namespace PalhasAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registrar([FromBody] CriarUsuarioCommand command, CancellationToken cancellationToken)
        {
            var resultado = await _mediator.Send(command, cancellationToken);
            return Ok(resultado);
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
        {
            var resultado = await _mediator.Send(command, cancellationToken);
            return Ok(resultado);
        }
    }
}
