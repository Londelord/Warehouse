using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.UnitsOfMeasure.Commands;

public record UpdateUnitOfMeasureCommand : IRequest<Result<GetUnitOfMeasureDto>>
{
    public long Id { get; init; }
    public string Name { get; init; }
    public bool IsActive { get; init; }
}