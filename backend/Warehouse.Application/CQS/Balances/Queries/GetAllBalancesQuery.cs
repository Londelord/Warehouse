using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.Balances.Queries;

public record GetAllBalancesQuery : IRequest<List<GetBalanceDto>>
{
    public List<string>? ResourceNames { get; init; } = null;
    public List<string>? UnitOfMeasureNames { get; init; } = null;
}