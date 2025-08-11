using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.Resources.Queries;

public record GetAllResourcesQuery : IRequest<List<GetResourceDto>>
{
    public bool Archived { get; init; } = false;
}