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

        public async Task<List<ContaFinanceira>> GetAllAsync(TipoConta? tipo, bool? pago, CancellationToken cancellationToken)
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

            return await query
                .OrderBy(c => c.Vencimento)
                .ToListAsync(cancellationToken);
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
