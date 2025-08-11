using System.ComponentModel.DataAnnotations.Schema;
using Warehouse.Domain.Common.Enums;

namespace Warehouse.Infrastructure.Entities;

[Table("ReceiptResources")]
public class ReceiptResourceEntity
{
    public long Id { get; set; }
    public long ResourceId { get; set; }
    public long UnitOfMeasureId { get; set; }
    public long ReceiptDocumentId { get; set; }
    public float Quantity { get; set; }

    [ForeignKey(nameof(ResourceId))] 
    public ResourceEntity Resource { get; set; } = null!;
    
    [ForeignKey(nameof(UnitOfMeasureId))]
    public UnitOfMeasureEntity UnitOfMeasure { get; set; } = null!;
    
    [ForeignKey(nameof(ReceiptDocumentId))]
    public ReceiptDocumentEntity ReceiptDocument { get; set; } = null!;
}