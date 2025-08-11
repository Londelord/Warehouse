using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Configurations;

public class ShipmentResourceConfiguration : IEntityTypeConfiguration<ShipmentResourceEntity>
{
    public void Configure(EntityTypeBuilder<ShipmentResourceEntity> builder)
    {
        builder.HasKey(sr => sr.Id);
        builder.Property(sr => sr.Quantity)
            .IsRequired();
        
        builder.HasOne(sr => sr.UnitOfMeasure)
            .WithMany(r => r.Shipments)
            .HasForeignKey(sr => sr.UnitOfMeasureId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(sr => sr.Resource)
            .WithMany(r => r.Shipments)
            .HasForeignKey(sr => sr.ResourceId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(sr => sr.ShipmentDocument)
            .WithMany(r => r.ShipmentResources)
            .HasForeignKey(sr => sr.ShipmentDocumentId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasCheckConstraint("CK_ShipmentResource_Quantity", "\"Quantity\" >= 0");
    }
}