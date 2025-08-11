using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ReceiptDocuments.Commands;

public record DeleteReceiptDocumentCommand : IRequest<Result<ReceiptDto>>
{
    public required long Id { get; init; }
}