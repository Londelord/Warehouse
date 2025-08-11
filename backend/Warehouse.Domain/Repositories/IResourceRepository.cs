using CSharpFunctionalExtensions;
using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface IResourceRepository : IRepository<Resource>
{
    Task<Resource?> GetByNameAsync(string name);
    Task<Resource?> GetByIdAsync(long id);
    Task AddAsync(Resource resource);
    Task<List<Resource>> GetAllAsync(bool archived = false);
    Task<Result<Resource>> UpdateAsync(Resource resource);
    Task<Resource> DeleteAsync(long id);
    Task<bool> FindUsageByIdAsync(long id);
}