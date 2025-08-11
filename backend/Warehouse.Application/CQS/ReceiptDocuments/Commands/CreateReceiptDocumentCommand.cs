using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.CQS.ReceiptDocuments.Commands;

public record CreateReceiptDocumentCommand : IRequest<Result<ReceiptDocument>>
{
    public required string Number { get; init; }
    public List<ReceiptResourceDto> Resources { get; init; } = new();
    public DateTime? Date { get; init; }
}