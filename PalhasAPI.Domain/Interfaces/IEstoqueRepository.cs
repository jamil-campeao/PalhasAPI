

using PalhasAPI.Domain.Entities;

namespace PalhasAPI.Domain.Interfaces
{
    public interface IEstoqueRepository
    {
        Task AddAsync(MovimentacaoEstoque movimentacao, CancellationToken cancellationToken);
        Task<(List<MovimentacaoEstoque> Itens, int Total)> GetAllAsync(Guid? produtoId, int pagina, int tamanhoPagina, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
