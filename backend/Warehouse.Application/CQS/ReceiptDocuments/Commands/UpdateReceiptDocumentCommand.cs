using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ReceiptDocuments.Commands;

public record UpdateReceiptDocumentCommand : IRequest<Result<ReceiptDto>>
{
    public required long Id { get; init; }
    public required string Number { get; init; }
    public DateTime? Date { get; init; }
    public List<ReceiptResourceDto>? Resources { get; init; }
}