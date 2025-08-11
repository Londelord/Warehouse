using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface IBalanceRepository : IRepository<Balance>
{
    Task<List<Balance>> GetAllAsync(List<string>? resourceNames = null, List<string>? unitsOfMeasureNames = null);
    Task IncreaseAsync(long resourceId, long unitOfMeasureId, float quantity);
    Task<bool> TryDecreaseAsync(long resourceId, long unitOfMeasureId, float quantity);
}