using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.Resources.Commands;

public record CreateResourceCommand : IRequest<Result<GetResourceDto>>
{
    public string Name { get; init; } =  string.Empty;
}