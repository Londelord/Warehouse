using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ShipmentDocuments.Queries;

public record GetAllShipmentsQuery : IRequest<List<GetShipmentDocumentDto>>
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public List<string>? Numbers { get; init; }
    public List<string>? ClientNames { get; init; }
    public List<string>? ResourceNames { get; init; }
    public List<string>? UnitOfMeasureNames { get; init; }
}
