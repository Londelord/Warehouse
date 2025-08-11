using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.Clients.Queries;

public record GetAllClientsQuery : IRequest<Result<List<GetClientDto>>>
{
    public bool Archived { get; init; } = false;
}