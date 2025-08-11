using CSharpFunctionalExtensions;
using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

public interface IClientRepository : IRepository<Client>
{
    Task AddAsync(Client client);
    Task<Client?> GetByNameAsync(string name);
    Task<Client?> GetByIdAsync(long id);
    Task<List<Client>> GetAllAsync(bool includeArchived);
    Task<Result<Client>> UpdateAsync(Client client);
    Task<Client> DeleteAsync(long id);
    Task<bool> FindUsageByIdAsync(long id);
}