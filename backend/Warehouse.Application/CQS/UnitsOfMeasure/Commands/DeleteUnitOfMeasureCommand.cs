using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.UnitsOfMeasure.Commands;

public record DeleteUnitOfMeasureCommand : IRequest<Result<GetUnitOfMeasureDto>>
{
    public long Id { get; init; }
}