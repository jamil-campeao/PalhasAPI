

using MediatR;
using PalhasAPI.Application.Common;
using PalhasAPI.Application.Financeiro.DTOs;
using PalhasAPI.Application.Pedidos.DTOs;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Pedidos.Queries.ListarPedidos
{
    public class ListarPedidosHandler : IRequestHandler<ListarPedidosQuery, PagedResult<PedidoDto>>
    {
        private readonly IPedidoRepository _repository;

        public ListarPedidosHandler(IPedidoRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<PedidoDto>> Handle(ListarPedidosQuery request, CancellationToken cancellationToken)
        {
            var (pedidos, totalItens) = await _repository.GetAllAsync(request.Pagina, request.TamanhoPagina, cancellationToken);

            var itens = pedidos.Select(p => new PedidoDto
            {
                Id = p.Id,
                Numero = p.Numero,
                ClienteId = p.ClienteId,
                NomeCliente = p.Cliente.Nome,
                Status = p.Status,
                StatusDescricao = p.Status.ToString(),
                Subtotal = p.Subtotal,
                Desconto = p.Desconto,
                Total = p.Total,
                Observacoes = p.Observacoes,
                CriadoEm = p.CriadoEm,
                Itens = p.Itens.Select(i => new ItemPedidoDto
                {
                    ProdutoId = i.ProdutoId,
                    NomeProduto = i.Produto.Nome,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    Subtotal = i.Subtotal
                }).ToList()
            }).ToList();

            return new PagedResult<PedidoDto>
            {
                Itens = itens,
                TotalItens = totalItens,
                Pagina = request.Pagina,
                TamanhoPagina = request.TamanhoPagina
            };

        }
    }
}
