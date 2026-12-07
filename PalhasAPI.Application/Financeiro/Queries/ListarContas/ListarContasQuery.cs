using MediatR;
using PalhasAPI.Application.Financeiro.DTOs;
using PalhasAPI.Domain.Enum;

namespace PalhasAPI.Application.Financeiro.Queries.ListarContas
{
    public record ListarContasQuery(
        TipoConta? Tipo = null,
        bool? Pago = null
        ) : IRequest<List<ContaFinanceiraDto>>;
}
