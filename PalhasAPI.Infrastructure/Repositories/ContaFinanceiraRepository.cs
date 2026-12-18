using Microsoft.EntityFrameworkCore;
using PalhasAPI.Domain.Entities;
using PalhasAPI.Domain.Enum;
using PalhasAPI.Domain.Interfaces;
using PalhasAPI.Infrastructure.Persistence;

namespace PalhasAPI.Infrastructure.Repositories
{
    public class ContaFinanceiraRepository : IContaFinanceiraRepository
    {
        private readonly PalhasDbContext _context;

        public ContaFinanceiraRepository(PalhasDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ContaFinanceira conta, CancellationToken cancellationToken)
        {
            await _context.ContasFinanceiras.AddAsync(conta, cancellationToken);
        }

        public async Task<ContaFinanceira?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.ContasFinanceiras.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<(List<ContaFinanceira> Itens, int Total)> GetAllAsync(TipoConta? tipo, bool? pago, int pagina, int tamanhoPagina, CancellationToken cancellationToken)
        {
            var query = _context.ContasFinanceiras.AsQueryable();

            if (tipo.HasValue)
            {
                query = query.Where(c => c.Tipo == tipo);
            }

            if (pago.HasValue)
            {
                query = query.Where(c => c.Pago == pago);
            }

            var total = await query.CountAsync(cancellationToken);

            var itens = await query
                .OrderBy(c => c.Vencimento)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync(cancellationToken);

            return (itens, total);
        }

        public Task UpdateAsync(ContaFinanceira conta, CancellationToken cancellationToken)
        {
            _context.ContasFinanceiras.Update(conta);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
