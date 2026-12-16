using MediatR;
using PalhasAPI.Application.Auth.DTOs;

namespace PalhasAPI.Application.Auth.Commands.CriarUsuario
{
    public record CriarUsuarioCommand(
        string Nome,
        string Email,
        string Senha,
        string Role = "operador"
        ) : IRequest<UsuarioDto>;
}
