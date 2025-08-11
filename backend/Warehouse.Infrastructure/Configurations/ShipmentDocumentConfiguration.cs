using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Domain.Aggregates;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Configurations;

public class ShipmentDocumentConfiguration : IEntityTypeConfiguration<ShipmentDocumentEntity>
{
    public void Configure(EntityTypeBuilder<ShipmentDocumentEntity> builder)
    {
        builder.HasKey(sd => sd.Id);
        builder.Property(sd => sd.Number).IsRequired().HasMaxLength(ShipmentDocument.NumberMaxLength);
        
        builder.HasOne(sd => sd.Client)
            .WithMany(s => s.Shipments)
            .HasForeignKey(sd => sd.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.Property(sd => sd.Date).IsRequired();
        builder.Property(sd => sd.Status).IsRequired();

        builder.HasIndex(sd => sd.Number).IsUnique();
    }
}