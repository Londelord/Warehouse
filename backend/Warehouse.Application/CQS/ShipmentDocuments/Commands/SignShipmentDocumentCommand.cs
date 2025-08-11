using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public record SignShipmentDocumentCommand(string Number) : IRequest<Result<GetShipmentDocumentDto>>;