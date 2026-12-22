

using MediatR;
using PalhasAPI.Domain.Entities;
using PalhasAPI.Domain.Exceptions;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Pedidos.Commands.AtualizarStatusPedido
{
    public class AtualizarStatusPedidoHandler : 
        IRequestHandler<AtualizarStatusPedidoCommand>
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IEstoqueRepository _estoqueRepository;

        public AtualizarStatusPedidoHandler(IPedidoRepository pedidoRepository, IProdutoRepository produtoRepository, IEstoqueRepository estoqueRepository)
        {
            _pedidoRepository = pedidoRepository;
            _produtoRepository = produtoRepository;
            _estoqueRepository = estoqueRepository;
        }


        public async Task Handle(AtualizarStatusPedidoCommand request, CancellationToken cancellationToken)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException("Pedido", request.Id);

            if (request.NovoStatus == Domain.Enum.StatusPedido.Cancelado)
            {
                foreach (var item in pedido.Itens)
                {
                    var produto = await _produtoRepository.GetByIdAsync(item.ProdutoId, cancellationToken) ?? throw new NotFoundException("Produto", item.ProdutoId);

                    produto.AdicionarEstoque(item.Quantidade);
                    await _produtoRepository.UpdateAsync(produto, cancellationToken);

                    var movimentacao = new MovimentacaoEstoque(item.ProdutoId, Domain.Enum.TipoMovimentacao.Entrada, item.Quantidade, "Cancelamento de pedido", pedido.Id);
                    await _estoqueRepository.AddAsync(movimentacao, cancellationToken);
                }
            }

            pedido.AtualizarStatus(request.NovoStatus);

            await _pedidoRepository.UpdateAsync(pedido, cancellationToken);
            await _pedidoRepository.SaveChangesAsync(cancellationToken);
        }
    }
}
