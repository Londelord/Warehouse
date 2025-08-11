using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.Clients.Commands;

public record DeleteClientCommand : IRequest<Result<GetClientDto>>
{
    public long Id { get; init; }
}