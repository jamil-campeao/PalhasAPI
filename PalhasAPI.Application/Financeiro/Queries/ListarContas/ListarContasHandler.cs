using MediatR;
using PalhasAPI.Application.Common;
using PalhasAPI.Application.Financeiro.DTOs;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Financeiro.Queries.ListarContas
{
    public class ListarContasHandler : IRequestHandler<ListarContasQuery, PagedResult<ContaFinanceiraDto>>
    {
        private readonly IContaFinanceiraRepository _repository;

        public ListarContasHandler(IContaFinanceiraRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<ContaFinanceiraDto>> Handle(ListarContasQuery request, CancellationToken cancellationToken)
        {
            var (contas, totalItens) = await _repository.GetAllAsync(request.Tipo, request.Pago, request.Pagina, request.TamanhoPagina, cancellationToken);

            var itens = contas.Select(c => new ContaFinanceiraDto
            {
                Id = c.Id,
                Descricao = c.Descricao,
                Valor = c.Valor,
                Tipo = c.Tipo,
                TipoDescricao = c.Tipo.ToString(),
                Vencimento = c.Vencimento,
                PagoEm = c.PagoEm,
                Pago = c.Pago,
                Categoria = c.Categoria,
                CriadoEm = c.CriadoEm,
                Vencida = !c.Pago && c.Vencimento < DateTime.UtcNow
            }).ToList();

            return new PagedResult<ContaFinanceiraDto>
            {
                Itens = itens,
                TotalItens = totalItens,
                Pagina = request.Pagina,
                TamanhoPagina = request.TamanhoPagina
            };

        }
    }
}
