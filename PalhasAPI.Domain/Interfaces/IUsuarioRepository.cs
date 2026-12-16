
using PalhasAPI.Domain.Entities;

namespace PalhasAPI.Infrastructure.Repositories
{
    public interface IUsuarioRepository
    {
        Task AddAsync(Usuario usuario, CancellationToken cancellationToken);
        Task<Usuario?> GetByEmailAsync(string email, CancellationToken cancellationToken);
        Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
