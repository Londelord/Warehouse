using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Configurations;

public class BalanceConfiguration : IEntityTypeConfiguration<BalanceEntity>
{
    public void Configure(EntityTypeBuilder<BalanceEntity> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasOne(b => b.Resource)
            .WithMany(r => r.Balances)
            .HasForeignKey(b => b.ResourceId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(b => b.UnitOfMeasure)
            .WithMany(um => um.Balances)
            .HasForeignKey(b => b.UnitOfMeasureId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(b => new { b.ResourceId, b.UnitOfMeasureId }).IsUnique(); ;
        builder.HasCheckConstraint("CK_Balance_Quantity", "\"Quantity\" >= 0");
    }
}