using System.ComponentModel.DataAnnotations.Schema;
using Warehouse.Domain.Common.Enums;

namespace Warehouse.Infrastructure.Entities;

[Table("Clients")]
public class ClientEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public ClientStatus Status { get; set; }

    public ICollection<ShipmentDocumentEntity> Shipments { get; set; } = new List<ShipmentDocumentEntity>();
}