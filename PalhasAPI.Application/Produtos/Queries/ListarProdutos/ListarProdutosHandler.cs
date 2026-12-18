using MediatR;
using PalhasAPI.Application.Common;
using PalhasAPI.Application.Produtos.DTOs;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Produtos.Queries.ListarProdutos
{
    public class ListarProdutosHandler : IRequestHandler<ListarProdutosQuery, PagedResult<ProdutoDto>>
    {
        private readonly IProdutoRepository _repository;

        public ListarProdutosHandler(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<ProdutoDto>> Handle(ListarProdutosQuery request, CancellationToken cancellationToken)
        {
            var (produtos, totalItens) = await _repository.GetAllAsync(request.Filtro, request.Pagina, request.TamanhoPagina, cancellationToken);

            var itens = produtos.Select(p => new ProdutoDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Descricao = p.Descricao,
                PrecoVenda = p.PrecoVenda,
                CustoProducao = p.CustoProducao,
                Unidade = p.Unidade,
                EstoqueAtual = p.EstoqueAtual,
                EstoqueMinimo = p.EstoqueMinimo,
                Ativo = p.Ativo,
                CriadoEm = p.CriadoEm
            }).ToList();

            return new PagedResult<ProdutoDto>
            {
                Itens = itens,
                TotalItens = totalItens,
                Pagina = request.Pagina,
                TamanhoPagina = request.TamanhoPagina
            };
        }
    }
}
