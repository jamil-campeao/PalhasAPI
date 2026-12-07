

using MediatR;
using PalhasAPI.Domain.Entities;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Financeiro.Commands.CriarConta
{
    public class CriarContaHandler : IRequestHandler<CriarContaCommand, Guid>
    {
        private readonly IContaFinanceiraRepository _repository;

        public CriarContaHandler(IContaFinanceiraRepository repository)
        {
            _repository = repository;    
        }


        public async Task<Guid> Handle(CriarContaCommand request, CancellationToken cancellationToken)
        {
            var conta = new ContaFinanceira(
                request.Descricao,
                request.Valor,
                request.Tipo,
                request.Vencimento,
                request.Categoria
                );

            await _repository.AddAsync(conta, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return conta.Id;
        }
    }
}
