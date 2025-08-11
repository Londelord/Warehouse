using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Initializers;

public static class BalancesInitializer
{
    public static async Task Initialize(WarehouseDbContext dbContext)
    {
        if (await dbContext.Balances.AnyAsync()) return;
        
        await AddAsync(dbContext, "Песок", "кг", 34.5f);
        await AddAsync(dbContext, "Арматура A500C", "шт", 400);
        await AddAsync(dbContext, "Керосин", "л", 55);
        await AddAsync(dbContext, "Щебень", "кг", 170);
        await AddAsync(dbContext, "Цемент", "кг", 300.67f);
        
        await dbContext.SaveChangesAsync();
    }

    private static async Task AddAsync(WarehouseDbContext context,
        string resourceName,
        string unitOfMeasureName,
        float quantity)
    {
        var resource = await context.Resources.FirstOrDefaultAsync(r => r.Name == resourceName);

        if (resource == null)
            throw new Exception($"Initializing error. Resource with name {resourceName} not found.");
        
        if (resource.Status == ResourceStatus.Archived)
            throw new Exception($"Initializing error. Resource with name {resourceName} is already archived.");

        var unitOfMeasure = await context.UnitOfMeasures.FirstOrDefaultAsync(u => u.Name == unitOfMeasureName);

        if (unitOfMeasure == null)
            throw new Exception($"Initializing error. UnitOfMeasure with name {unitOfMeasureName} not found.");

        if (unitOfMeasure.Status == UnitOfMeasureStatus.Archived)
            throw new Exception(
                $"Initializing error. UnitOfMeasure with name {unitOfMeasureName} is already archived.");

        var balance = new BalanceEntity
            { ResourceId = resource.Id, UnitOfMeasureId = unitOfMeasure.Id, Quantity = quantity };
        
        await context.Balances.AddAsync(balance);
    }
}