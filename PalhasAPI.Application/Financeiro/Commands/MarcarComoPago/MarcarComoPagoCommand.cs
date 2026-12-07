using MediatR;

namespace PalhasAPI.Application.Financeiro.Commands.MarcarComoPago
{
    public record MarcarComoPagoCommand(Guid Id) : IRequest;
}
