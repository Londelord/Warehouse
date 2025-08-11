using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ReceiptDocuments.Queries;

public record GetAllReceiptsQuery : IRequest<List<ReceiptDto>>
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public List<string>? Numbers { get; init; }
    public List<string>? ResourceNames { get; init; }
    public List<string>? UnitOfMeasureNames { get; init; }
}
