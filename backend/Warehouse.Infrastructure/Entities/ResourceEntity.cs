using System.ComponentModel.DataAnnotations.Schema;
using Warehouse.Domain.Common.Enums;

namespace Warehouse.Infrastructure.Entities;

[Table("Resources")]
public class ResourceEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ResourceStatus Status { get; set; }

    public ICollection<BalanceEntity> Balances { get; set; } = new List<BalanceEntity>();
    public ICollection<ReceiptResourceEntity> Receipts { get; set; } = new List<ReceiptResourceEntity>();
    public ICollection<ShipmentResourceEntity> Shipments { get; set; } = new List<ShipmentResourceEntity>();
}