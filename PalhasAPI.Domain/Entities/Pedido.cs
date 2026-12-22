using PalhasAPI.Domain.Enum;
using PalhasAPI.Domain.Exceptions;

namespace PalhasAPI.Domain.Entities
{
    public class Pedido
    {
        public Guid Id { get; private set; }
        public string Numero { get; private set; }
        public Guid ClienteId { get; private set; }
        public Cliente Cliente { get; private set; }
        public DateTime CriadoEm { get; private set; }
        public StatusPedido Status { get; private set; }
        public decimal Subtotal { get; private set; }
        public decimal Desconto { get; private set; }
        public decimal Total { get; private set; }
        public string? Observacoes { get; private set; }


        // Navegação
        public ICollection<ItemPedido> Itens { get; private set; } = [];
        public ICollection<Pagamento> Pagamentos { get; private set; } = [];


        public Pedido(string numero, Guid clienteId, string? observacoes)
        {
            Id = Guid.NewGuid();
            Numero = numero;
            ClienteId = clienteId;
            CriadoEm = DateTime.UtcNow;
            Status = StatusPedido.Pendente ;
            Subtotal = 0;
            Desconto = 0;
            Total = 0;
            Observacoes = observacoes;
        }


        public void AdicionarItem(ItemPedido item)
        {
            Itens.Add(item);
            Subtotal += item.Subtotal;
            Total = Subtotal - Desconto;
        }

        public void AplicarDesconto(decimal desconto)
        {
            Desconto = desconto;
            Total = Subtotal - Desconto;
        }

        public void AdicionarPagamento(Pagamento pagamento)
        {
            Pagamentos.Add(pagamento);
        }

        public void AtualizarStatus(StatusPedido novoStatus)
        {
            if (!System.Enum.IsDefined(typeof(StatusPedido), novoStatus))
            {
                throw new BusinessException($"Status '{novoStatus}' inválido.");
            }

            var transicoesValidas = new Dictionary<StatusPedido, List<StatusPedido>>
            {
                { StatusPedido.Pendente, [StatusPedido.Confirmado, StatusPedido.Cancelado] },
                { StatusPedido.Confirmado, [StatusPedido.EmProducao, StatusPedido.Cancelado] },
                { StatusPedido.EmProducao, [StatusPedido.Pronto, StatusPedido.Cancelado] },
                { StatusPedido.Pronto, [StatusPedido.Entregue, StatusPedido.Cancelado] },
                { StatusPedido.Entregue, [] },
                { StatusPedido.Cancelado, [] }
            };

            if (!transicoesValidas[Status].Contains(novoStatus))
            {
                throw new BusinessException($"Não é possível mudar o status de '{Status}' para '{novoStatus}'.");
            }

            Status = novoStatus;
        }
    }
}
