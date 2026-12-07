

using PalhasAPI.Domain.Entities;
using PalhasAPI.Domain.Enum;

namespace PalhasAPI.Domain.Interfaces
{
    public interface IContaFinanceiraRepository
    {
        Task AddAsync(ContaFinanceira conta, CancellationToken cancellationToken);
        Task<ContaFinanceira?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<ContaFinanceira>> GetAllAsync(TipoConta? tipo, bool? pago, CancellationToken cancellationToken);
        Task UpdateAsync(ContaFinanceira conta, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
