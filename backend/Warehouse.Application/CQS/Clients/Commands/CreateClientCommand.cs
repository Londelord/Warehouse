using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.Clients.Commands;

public record CreateClientCommand : IRequest<Result<CreateClientDto>>
{
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
}