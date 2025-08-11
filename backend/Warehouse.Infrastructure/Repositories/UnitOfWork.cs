using Warehouse.Application;
using Warehouse.Domain.Interfaces;
using Warehouse.Infrastructure.DbContexts;

namespace Warehouse.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly WarehouseDbContext _context;

    public UnitOfWork(WarehouseDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}