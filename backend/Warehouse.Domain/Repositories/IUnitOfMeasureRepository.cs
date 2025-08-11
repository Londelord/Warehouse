using CSharpFunctionalExtensions;
using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface IUnitOfMeasureRepository : IRepository<UnitOfMeasure>
{
    Task<List<UnitOfMeasure>> GetAllAsync(bool archived = false);
    Task<UnitOfMeasure?> GetByIdAsync(long id);
    Task<Result<UnitOfMeasure>> UpdateAsync(UnitOfMeasure unitOfMeasure);
    Task<UnitOfMeasure> DeleteAsync(long id);
    Task AddAsync(UnitOfMeasure unitOfMeasure);
    Task<UnitOfMeasure?> GetByNameAsync(string name);
    Task<bool> FindUsageByIdAsync(long id);
}