using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public record DeleteShipmentDocumentCommand : IRequest<Result<GetShipmentDocumentDto>>
{
    public required long Id { get; init; }
}