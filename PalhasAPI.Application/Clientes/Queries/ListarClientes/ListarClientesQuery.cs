using MediatR;
using PalhasAPI.Application.Clientes.DTOs;
using PalhasAPI.Application.Common;

namespace PalhasAPI.Application.Clientes.Queries.ListarClientes
{
    public record ListarClientesQuery(
        string? Filtro = null,
        int Pagina = 1,
        int TamanhoPagina = 10
        ) : IRequest<PagedResult<ClienteDTO>>;
}
