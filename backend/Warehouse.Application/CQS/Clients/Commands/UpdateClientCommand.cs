using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.Clients.Commands;

public record UpdateClientCommand : IRequest<Result<GetClientDto>>
{
    public long Id { get; init; }
    public required string Name { get; init; }
    public required string Address { get; init; }
    public bool IsActive { get; init; }
}