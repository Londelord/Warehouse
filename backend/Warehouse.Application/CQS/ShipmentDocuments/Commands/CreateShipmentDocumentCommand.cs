using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public record CreateShipmentDocumentCommand : IRequest<Result<GetShipmentDocumentDto>>
{
    public required string Number { get; init; }
    public required string ClientName { get; init; }
    public DateTime? Date { get; init; }
    public List<ShipmentResourceDto> Resources { get; init; } = new();
}