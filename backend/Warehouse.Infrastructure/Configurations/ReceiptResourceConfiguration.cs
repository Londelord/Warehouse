using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Configurations;

public class ReceiptResourceConfiguration : IEntityTypeConfiguration<ReceiptResourceEntity>
{
    public void Configure(EntityTypeBuilder<ReceiptResourceEntity> builder)
    {
        builder.HasKey(r => r.Id);
        builder.HasCheckConstraint("CK_ReceiptResource_Quantity", "\"Quantity\" >= 0");
        
        builder.HasOne(r => r.Resource)
            .WithMany(r => r.Receipts)
            .HasForeignKey(r => r.ResourceId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(r => r.UnitOfMeasure)
            .WithMany(r => r.Receipts)
            .HasForeignKey(r => r.UnitOfMeasureId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(r => r.ReceiptDocument)
            .WithMany(rd => rd.ReceiptResources)
            .HasForeignKey(r => r.ReceiptDocumentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}