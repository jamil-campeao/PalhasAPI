
using MediatR;
using PalhasAPI.Application.Clientes.DTOs;
using PalhasAPI.Application.Common;
using PalhasAPI.Domain.Interfaces;

namespace PalhasAPI.Application.Clientes.Queries.ListarClientes
{
    public class ListarClientesHandler : IRequestHandler<ListarClientesQuery, PagedResult<ClienteDTO>>
    {
        private readonly IClienteRepository _repository;

        public ListarClientesHandler(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<ClienteDTO>> Handle(ListarClientesQuery request, CancellationToken cancellationToken)
        {
            var (clientes, totalItens) = await _repository.GetAllAsync(request.Filtro, request.Pagina, request.TamanhoPagina, cancellationToken);

            var itens = clientes.Select(c => new ClienteDTO
            {
                Id = c.Id,
                Nome = c.Nome,
                Telefone = c.Telefone,
                Observacoes = c.Observacoes,
                Ativo = c.Ativo,
                CriadoEm = c.CriadoEm
            }).ToList();

            return new PagedResult<ClienteDTO>
            {
                Itens = itens,
                TotalItens = totalItens,
                Pagina = request.Pagina,
                TamanhoPagina = request.TamanhoPagina
            };
        }
    }
}
