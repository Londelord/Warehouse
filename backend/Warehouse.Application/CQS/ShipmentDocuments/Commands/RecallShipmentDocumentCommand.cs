using CSharpFunctionalExtensions;
using MediatR;
using Warehouse.Application.DTOs;

namespace Warehouse.Application.CQS.ShipmentDocuments.Commands;

public record RecallShipmentDocumentCommand(string Number) : IRequest<Result<GetShipmentDocumentDto>>;