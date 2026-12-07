using MediatR;
using PalhasAPI.Application.Financeiro.DTOs;

namespace PalhasAPI.Application.Financeiro.Queries.BuscarPorId
{
    public record BuscarContaPorIdQuery(Guid Id) : IRequest<ContaFinanceiraDto?>;
}
