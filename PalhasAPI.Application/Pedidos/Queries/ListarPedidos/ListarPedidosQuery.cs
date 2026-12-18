

using MediatR;
using PalhasAPI.Application.Common;
using PalhasAPI.Application.Pedidos.DTOs;

namespace PalhasAPI.Application.Pedidos.Queries.ListarPedidos
{
    public record ListarPedidosQuery(
        int Pagina = 1,
        int TamanhoPagina = 10
        ) : IRequest<PagedResult<PedidoDto>>;
}
