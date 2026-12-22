
using Microsoft.EntityFrameworkCore;
using PalhasAPI.Domain.Entities;
using PalhasAPI.Domain.Interfaces;
using PalhasAPI.Infrastructure.Persistence;

namespace PalhasAPI.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly PalhasDbContext _context;

        public ProdutoRepository(PalhasDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Produto produto, CancellationToken cancellationToken)
        {
            await _context.Produtos.AddAsync(produto, cancellationToken);
        }

        public async Task<Produto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<(List<Produto> Itens, int Total)> GetAllAsync(string? filtro, int pagina, int tamanhoPagina, CancellationToken cancellationToken)
        {
            var query = _context.Produtos.Where(p => p.Ativo).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                query = query.Where(p => EF.Functions.ILike(p.Nome, $"%{filtro}%"));
            }

            var total = await query.CountAsync(cancellationToken);

            var itens = await query
                .OrderBy(p => p.Nome)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync(cancellationToken);

            return (itens, total);

        }

        public Task UpdateAsync(Produto produto, CancellationToken cancellationToken)
        {
            _context.Produtos.Update(produto);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
