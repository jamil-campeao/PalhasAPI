

using MediatR;
using PalhasAPI.Application.Common;
using PalhasAPI.Application.Estoque.DTOs;

namespace PalhasAPI.Application.Estoque.Queries.ListarMovimentacoes
{
    public record ListarMovimentacoesQuery(
        Guid? ProdutoId = null,
        int Pagina = 1,
        int TamanhoPagina = 10
        ) : 
        IRequest<PagedResult<MovimentacaoDto>>;
}
