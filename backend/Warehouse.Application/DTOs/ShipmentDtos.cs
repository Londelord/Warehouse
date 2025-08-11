using Warehouse.Domain.Common.Enums;

namespace Warehouse.Application.DTOs;

public record ShipmentResourceDto(string ResourceName, string UnitOfMeasureName, float Quantity);

public record GetShipmentDocumentDto(
    long Id,
    string Number,
    string ClientName,
    DateTime Date,
    ShipmentStatus Status,
    List<ShipmentResourceItemDto> Resources);

public record ShipmentResourceItemDto(
    long Id,
    string ResourceName,
    string UnitOfMeasureName,
    float Quantity);