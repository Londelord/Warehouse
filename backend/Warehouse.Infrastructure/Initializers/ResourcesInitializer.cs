using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Common.Enums;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Initializers;

public static class ResourcesInitializer
{
    public static async Task Initialize(WarehouseDbContext dbContext)
    {
        if (await dbContext.Resources.AnyAsync())
            return;

        var resources = new List<ResourceEntity>
        {
            new() { Name = "Песок", Status = ResourceStatus.Active },
            new() { Name = "Цемент", Status = ResourceStatus.Active },
            new() { Name = "Щебень", Status = ResourceStatus.Active },
            new() { Name = "Керосин", Status = ResourceStatus.Active },
            new() { Name = "Проф-лист", Status = ResourceStatus.Archived },
            new() { Name = "Гипсокартон", Status = ResourceStatus.Active },
            new() { Name = "Арматура A500C", Status = ResourceStatus.Active },
            new() { Name = "Арматура A400", Status = ResourceStatus.Archived },
            new() { Name = "Арматура A240", Status = ResourceStatus.Archived },
        };

        await dbContext.Resources.AddRangeAsync(resources);
        await dbContext.SaveChangesAsync();
    }
}