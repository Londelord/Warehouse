namespace Warehouse.Application.DTOs;

public record GetClientDto(long Id, string Name, string Address, bool IsActive);