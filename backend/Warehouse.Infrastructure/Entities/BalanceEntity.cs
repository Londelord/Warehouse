using System.ComponentModel.DataAnnotations.Schema;
using Warehouse.Domain.Entities;

namespace Warehouse.Infrastructure.Entities;

[Table("Balances")]
public class BalanceEntity
{
    public long Id { get; set; }
    public long ResourceId { get; set; }
    public long UnitOfMeasureId { get; set; }
    public float Quantity { get; set; }

    [ForeignKey(nameof(ResourceId))] 
    public ResourceEntity Resource { get; set; } = null!;
    
    [ForeignKey(nameof(UnitOfMeasureId))]
    public UnitOfMeasureEntity UnitOfMeasure { get; set; } = null!;
}