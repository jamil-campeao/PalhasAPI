using MediatR;
using PalhasAPI.Application.Common;
using PalhasAPI.Application.Financeiro.DTOs;
using PalhasAPI.Domain.Enum;

namespace PalhasAPI.Application.Financeiro.Queries.ListarContas
{
    public record ListarContasQuery(
        TipoConta? Tipo = null,
        bool? Pago = null,
        int Pagina = 1,
        int TamanhoPagina = 10
        ) : IRequest<PagedResult<ContaFinanceiraDto>>;
}
