namespace Warehouse.Application.DTOs;

public record GetBalanceDto(long Id, string ResourceName, string UnitOfMeasureName, float Quantity);