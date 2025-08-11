using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Common.Enums;

namespace Warehouse.Domain.Repositories;

public interface IShipmentDocumentRepository : IRepository<ShipmentDocument>
{  
    Task<ShipmentDocument?> GetByIdAsync(long id);
    Task<ShipmentDocument?> GetByNumberAsync(string number);
    Task<ShipmentDocument?> GetWithResourcesByNumberAsync(string number);
    Task UpdateAsync(ShipmentDocument shipmentDocument);
    Task AddAsync(ShipmentDocument shipmentDocument);
    Task SetStatusAsync(string number, ShipmentStatus status);
    Task RemoveAsync(long id);
    Task<List<ShipmentDocument>> GetAllAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        List<string>? numbers = null,
        List<string>? clientNames = null,
        List<string>? resourceNames = null,
        List<string>? unitOfMeasureNames = null);
}