using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.Resources.Commands;

public record UpdateResourceCommand : IRequest<Result<GetResourceDto>>
{
    public long Id { get; init; }
    public required string Name { get; init; }
    public bool IsActive { get; init; }
}