using System.ComponentModel.DataAnnotations.Schema;

namespace Warehouse.Infrastructure.Entities;

[Table("ReceiptDocuments")]
public class ReceiptDocumentEntity
{
    public long Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    
    public ICollection<ReceiptResourceEntity> ReceiptResources { get; set; } = new List<ReceiptResourceEntity>();
}