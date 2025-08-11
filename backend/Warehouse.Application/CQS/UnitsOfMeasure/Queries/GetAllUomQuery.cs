using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.UnitsOfMeasure.Queries;

public record GetAllUomQuery : IRequest<List<GetUnitOfMeasureDto>>
{
    public bool Archived { get; init; } = false;
}