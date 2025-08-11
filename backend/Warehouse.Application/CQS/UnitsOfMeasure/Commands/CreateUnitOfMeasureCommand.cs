using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.UnitsOfMeasure.Commands;

public record CreateUnitOfMeasureCommand : IRequest<Result<GetUnitOfMeasureDto>>
{
    public required string Name { get; init; }
}