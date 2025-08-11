using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Common.Enums;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Initializers;

public static class UnitsOfMeasureInitializer
{
    public static async Task Initialize(WarehouseDbContext dbContext)
    {
        if (await dbContext.UnitOfMeasures.AnyAsync())
            return;
        
        var units = new List<UnitOfMeasureEntity>
        {
            new() { Name = "кг", Status = UnitOfMeasureStatus.Active },
            new() { Name = "м", Status = UnitOfMeasureStatus.Active },
            new() { Name = "м3", Status = UnitOfMeasureStatus.Active },
            new() { Name = "г", Status = UnitOfMeasureStatus.Archived },
            new() { Name = "см3", Status = UnitOfMeasureStatus.Active },
            new() { Name = "мм3", Status = UnitOfMeasureStatus.Archived },
            new() { Name = "т", Status = UnitOfMeasureStatus.Active },
            new() { Name = "л", Status = UnitOfMeasureStatus.Active },
            new() { Name = "ц", Status = UnitOfMeasureStatus.Archived },
            new() { Name = "шт", Status = UnitOfMeasureStatus.Active },
        };
        
        await dbContext.AddRangeAsync(units);
        await dbContext.SaveChangesAsync();
    }
}