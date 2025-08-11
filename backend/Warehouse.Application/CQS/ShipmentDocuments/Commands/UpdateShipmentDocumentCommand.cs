using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public record UpdateShipmentDocumentCommand : IRequest<Result<GetShipmentDocumentDto>>
{
    public required long Id { get; init; }
    public required string Number { get; init; }
    public required string Client { get; init; }
    public DateTime? Date { get; init; }
    public required List<ShipmentResourceDto> Resources { get; init; }
}