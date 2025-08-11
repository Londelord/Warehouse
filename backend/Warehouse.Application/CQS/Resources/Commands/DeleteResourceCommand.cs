using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.Resources.Commands;

public record DeleteResourceCommand : IRequest<Result<GetResourceDto>>
{
    public long Id { get; init; }
}