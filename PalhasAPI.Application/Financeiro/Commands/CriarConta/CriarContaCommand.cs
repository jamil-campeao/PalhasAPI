

using MediatR;
using PalhasAPI.Domain.Enum;

namespace PalhasAPI.Application.Financeiro.Commands.CriarConta
{
    public record CriarContaCommand(
        string Descricao,
        decimal Valor,
        TipoConta Tipo,
        DateTime Vencimento,
        string? Categoria
        ) : IRequest<Guid>;
}
