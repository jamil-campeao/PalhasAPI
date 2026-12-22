using Microsoft.EntityFrameworkCore;
using PalhasAPI.Domain.Entities;
using PalhasAPI.Domain.Interfaces;
using PalhasAPI.Infrastructure.Persistence;

namespace PalhasAPI.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly PalhasDbContext _context;

        public ClienteRepository(PalhasDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Cliente cliente, CancellationToken cancellationToken)
        {
            await _context.Clientes.AddAsync(cliente, cancellationToken);
        }

        public async Task<Cliente?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task UpdateAsync (Cliente cliente, CancellationToken cancellationToken)
        {
            _context.Clientes.Update(cliente);
            return Task.CompletedTask;
        }

        public async Task<(List<Cliente> Itens, int Total)> GetAllAsync(string? filtro, int pagina, int tamanhoPagina, CancellationToken cancellationToken)
        {
            var query = _context.Clientes.Where(c => c.Ativo).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                query = query.Where(c => EF.Functions.ILike(c.Nome, $"%{filtro}%") || EF.Functions.ILike(c.Telefone, $"%{filtro}%"));
            }

            var total = await query.CountAsync(cancellationToken);

            var itens = await query
                .OrderBy(c => c.Nome)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync(cancellationToken);

            return (itens, total);
        }

    }
}
