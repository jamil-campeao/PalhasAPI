

using MediatR;
using PalhasAPI.Application.IA.DTOs;

namespace PalhasAPI.Application.IA.Commands.EnviarMensagem
{
    public record EnviarMensagemCommand(string Mensagem) : IRequest<RespostaIADto>;
}
