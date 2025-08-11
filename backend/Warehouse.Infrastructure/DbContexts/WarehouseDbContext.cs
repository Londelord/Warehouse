using Microsoft.EntityFrameworkCore;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.DbContexts;

public class WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : DbContext(options)
{
    public DbSet<ResourceEntity> Resources { get; set; }
    public DbSet<UnitOfMeasureEntity> UnitOfMeasures { get; set; }
    public DbSet<ClientEntity> Clients { get; set; }
    public DbSet<BalanceEntity> Balances { get; set; }
    public DbSet<ReceiptDocumentEntity> ReceiptDocuments { get; set; }
    public DbSet<ReceiptResourceEntity> ReceiptResources { get; set; }
    public DbSet<ShipmentDocumentEntity> ShipmentDocuments { get; set; }
    public DbSet<ShipmentResourceEntity> ShipmentResources { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WarehouseDbContext).Assembly);
    }
}