using MediatR;
using PalhasAPI.Application.IA.DTOs;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.IA.Commands.EnviarMensagem
{
    public class EnviarMensagemHandler : IRequestHandler<EnviarMensagemCommand, RespostaIADto>
    {
        private readonly IIAService _iaService;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IContaFinanceiraRepository _contaFinanceiraRepository;
        private readonly IPedidoRepository _pedidoRepository;


        public EnviarMensagemHandler(
            IIAService iaService,
            IProdutoRepository produtoRepository,
            IContaFinanceiraRepository contaFinanceiraRepository,
            IPedidoRepository pedidoRepository
            )
        {
            _iaService = iaService;
            _produtoRepository = produtoRepository;
            _contaFinanceiraRepository = contaFinanceiraRepository;
            _pedidoRepository = pedidoRepository;
        }

       

        public async Task<RespostaIADto> Handle(EnviarMensagemCommand request, CancellationToken cancellationToken)
        {
            var (produtos, _) = await _produtoRepository.GetAllAsync(null, 1, 100, cancellationToken);
            var (contas, _) = await _contaFinanceiraRepository.GetAllAsync(null, null, 1, 100, cancellationToken);
            var (pedidos, _) = await _pedidoRepository.GetAllAsync(1, 100, cancellationToken);

            var contexto = $"""
            Você é uma assistente de negócios para uma confeiteira que vende palhas italianas.
            Responda sempre em português, de forma simples e direta.
            
            === DADOS DO NEGÓCIO ===
            
            PRODUTOS EM ESTOQUE:
            {string.Join("\n", produtos.Select(p => $"- {p.Nome}: {p.EstoqueAtual} unidades (mínimo: {p.EstoqueMinimo}), preço: R$ {p.PrecoVenda:F2}"))}
            
            CONTAS A PAGAR (não pagas):
            {string.Join("\n", contas.Where(c => !c.Pago && c.Tipo == Domain.Enum.TipoConta.Pagar).Select(c => $"- {c.Descricao}: R$ {c.Valor:F2}, vence em {c.Vencimento:dd/MM/yyyy}"))}
            
            CONTAS A RECEBER (não pagas):
            {string.Join("\n", contas.Where(c => !c.Pago && c.Tipo == Domain.Enum.TipoConta.Receber).Select(c => $"- {c.Descricao}: R$ {c.Valor:F2}, vence em {c.Vencimento:dd/MM/yyyy}"))}
            
            PEDIDOS RECENTES (últimos 10):
            {string.Join("\n", pedidos.Take(10).Select(p => $"- Pedido {p.Numero}: R$ {p.Total:F2} - {p.Status}"))}
            """;


            var resposta = await _iaService.EnviarMensagemAsync(request.Mensagem, contexto, cancellationToken);

            return new RespostaIADto
            {
                Pergunta = request.Mensagem,
                Resposta = resposta,
                RespondidoEm = DateTime.UtcNow
            };
        }
    }
}
