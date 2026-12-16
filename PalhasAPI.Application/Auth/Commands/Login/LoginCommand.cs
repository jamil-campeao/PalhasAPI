using MediatR;
using PalhasAPI.Application.Auth.DTOs;

namespace PalhasAPI.Application.Auth.Commands.Login
{
    public record LoginCommand(
        string Email,
        string Senha
        ) : IRequest<LoginDto>;
}
