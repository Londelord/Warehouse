using System.ComponentModel.DataAnnotations.Schema;

namespace Warehouse.Infrastructure.Entities;

[Table("ShipmentResources")]
public class ShipmentResourceEntity
{
    public long Id { get; set; }
    public long ResourceId { get; set; }
    public long UnitOfMeasureId { get; set; }
    public long ShipmentDocumentId { get; set; }
    public float Quantity { get; set; }
    
    [ForeignKey(nameof(ResourceId))]
    public ResourceEntity Resource { get; set; } = null!;
    
    [ForeignKey(nameof(UnitOfMeasureId))]
    public UnitOfMeasureEntity UnitOfMeasure { get; set; } = null!;
    
    [ForeignKey(nameof(ShipmentDocumentId))]
    public ShipmentDocumentEntity ShipmentDocument { get; set; } = null!;
}