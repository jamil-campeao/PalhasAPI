

using MediatR;
using PalhasAPI.Domain.Exceptions;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Financeiro.Commands.MarcarComoPago
{
    public class MarcarComoPagoHandler : IRequestHandler<MarcarComoPagoCommand>
    {
        private readonly IContaFinanceiraRepository _repository;

        public MarcarComoPagoHandler(IContaFinanceiraRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(MarcarComoPagoCommand request, CancellationToken cancellationToken)
        {
            var conta = await _repository.GetByIdAsync(request.Id, cancellationToken) ?? throw new NotFoundException("Conta Financeira", request.Id);

            conta.MarcarComoPago();

            await _repository.UpdateAsync(conta, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);
        }
    }
}
