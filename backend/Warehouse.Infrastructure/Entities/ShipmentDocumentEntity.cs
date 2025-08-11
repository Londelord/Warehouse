using System.ComponentModel.DataAnnotations.Schema;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;

namespace Warehouse.Infrastructure.Entities;

[Table("ShipmentDocuments")]
public class ShipmentDocumentEntity
{
    public long Id { get; set; }
    public string Number { get; set; } = null!;
    public long ClientId { get; set; }
    public DateTime Date { get; set; }
    public ShipmentStatus Status { get; set; }
    
    [ForeignKey(nameof(ClientId))]
    public ClientEntity Client { get; set; } = null!;
    
    public ICollection<ShipmentResourceEntity> ShipmentResources { get; set; } = new List<ShipmentResourceEntity>();
}