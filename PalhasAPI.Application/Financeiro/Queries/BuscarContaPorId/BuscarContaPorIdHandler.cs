using MediatR;
using PalhasAPI.Application.Financeiro.DTOs;
using PalhasAPI.Application.Financeiro.Queries.BuscarPorId;
using PalhasAPI.Domain.Exceptions;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Financeiro.Queries.BuscarContaPorId
{
    public class BuscarContaPorIdHandler : IRequestHandler<BuscarContaPorIdQuery, ContaFinanceiraDto>
    {
        private readonly IContaFinanceiraRepository _repository;

        public BuscarContaPorIdHandler(IContaFinanceiraRepository repository)
        {
            _repository = repository;
        }

        public async Task<ContaFinanceiraDto?> Handle(BuscarContaPorIdQuery request, CancellationToken cancellationToken)
        {
            var conta = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException("Conta financeira", request.Id);

            return new ContaFinanceiraDto
            {
                Id = conta.Id,
                Descricao = conta.Descricao,
                Valor = conta.Valor,
                Tipo = conta.Tipo,
                TipoDescricao = conta.Tipo.ToString(),
                Vencimento = conta.Vencimento,
                PagoEm = conta.PagoEm,
                Pago = conta.Pago,
                Categoria = conta.Categoria,
                CriadoEm = conta.CriadoEm,
                Vencida = !conta.Pago && conta.Vencimento < DateTime.UtcNow
            };
        }
    }
}
