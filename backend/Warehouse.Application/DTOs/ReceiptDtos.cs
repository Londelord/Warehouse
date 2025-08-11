namespace Warehouse.Application.DTOs;

public record ReceiptResourceDto(string ResourceName, string UnitOfMeasureName, float Quantity);

public record ReceiptDto(
    long Id,
    string Number,
    DateTime Date,
    List<ReceiptResourceItemDto> Resources);

public record ReceiptResourceItemDto(
    long Id,
    string ResourceName,
    string UnitOfMeasureName,
    float Quantity);