
using MediatR;
using PalhasAPI.Application.Common;
using PalhasAPI.Application.Produtos.DTOs;

namespace PalhasAPI.Application.Produtos.Queries.ListarProdutos
{
    public record ListarProdutosQuery(
        string? Filtro = null,
        int Pagina = 1,
        int TamanhoPagina = 10
        ) : IRequest<PagedResult<ProdutoDto>>;
}
