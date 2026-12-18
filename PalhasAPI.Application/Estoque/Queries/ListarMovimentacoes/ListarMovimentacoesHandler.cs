

using MediatR;
using PalhasAPI.Application.Common;
using PalhasAPI.Application.Estoque.DTOs;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Estoque.Queries.ListarMovimentacoes
{
    public class ListarMovimentacoesHandler : IRequestHandler<ListarMovimentacoesQuery, PagedResult<MovimentacaoDto>>
    {
        private readonly IEstoqueRepository _repository;


        public ListarMovimentacoesHandler(IEstoqueRepository repository)
        {
            _repository = repository;
        }


        public async Task<PagedResult<MovimentacaoDto>> Handle(ListarMovimentacoesQuery request, CancellationToken cancellationToken)
        {
            var (movimentacoes, totalItens) = await _repository.GetAllAsync(request.ProdutoId, request.Pagina, request.TamanhoPagina, cancellationToken);
            
            var itens = movimentacoes.Select(m => new MovimentacaoDto
            {
                Id = m.Id,
                ProdutoId = m.ProdutoId,
                NomeProduto = m.Produto.Nome,
                Tipo = m.Tipo,
                Quantidade = m.Quantidade,
                Motivo = m.Motivo,
                CriadoEm = m.CriadoEm
            }).ToList();

            return new PagedResult<MovimentacaoDto>
            {
                Itens = itens,
                TotalItens = totalItens,
                Pagina = request.Pagina,
                TamanhoPagina = request.TamanhoPagina
            };
        }
    }
}
